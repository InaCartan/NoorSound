using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoorSound.Models.Audio;
using NoorSound.Services.Interfaces;

namespace NoorSound.ViewModels.AudioPlay
{
    public partial class AddAudioViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;


        [ObservableProperty]
        public partial string NewAudioName { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string NewImageUrl { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string NewImagePath { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string NewAudioUrl { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string NewAudioPath { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsBusy { get; set; }

        private const long MaxAudioBytes = 50L * 1024 * 1024; // 50 MB
        private const long MaxImageBytes = 5L * 1024 * 1024; // 5 MB
        private bool _saved;   // true after the audio is saved in the database
        private bool _left;    // true after the user leaves the page

        public AddAudioViewModel(
            IDataService dataService, 
            IAuthService authService, 
            IDialogService dialogService,
            INavigationService navigationService)
        {
            _dataService = dataService;
            _authService = authService;
            _dialogService = dialogService;
            _navigationService = navigationService;
        }


        // show if the file is too large.
        private static bool IsTooLarge(FileResult file, long maxBytes)
        {
            // The picker gives a real file path, so the size can be read without loading the file.
            // The picker is the screen the user sees when they tap "Choose file"
            if (!string.IsNullOrEmpty(file.FullPath) && File.Exists(file.FullPath))
                return new FileInfo(file.FullPath).Length > maxBytes;

            // size unknown, then In Shaa Allah ta'ala the supabase bucket will handle the size limit.
            return false;
        }


        // Deletes a file from storage and never throws
        private async Task TryDeleteAsync(string bucket, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try { await _dataService.DeleteFileFromStorage(bucket, path); }
            catch { }
        }

        // Called when the user leaves the page
        public async Task DiscardUnsavedFilesAsync()
        {
            _left = true;
            if (_saved) return;

            var audioPath = NewAudioPath;
            var imagePath = NewImagePath;
            NewAudioPath = NewAudioUrl = NewImagePath = NewImageUrl = string.Empty;

            await TryDeleteAsync("audio-files", audioPath);
            await TryDeleteAsync("images", imagePath);
        }


        [RelayCommand]
        private async Task PickAudio()
        {
            try
            {
                var audioTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS, new[] { "public.audio" } },
                    { DevicePlatform.Android, new[] { "audio/*" } },
                    { DevicePlatform.WinUI, new[] { ".mp3", ".wav", ".m4a", ".aac" } },
                    { DevicePlatform.macOS, new[] { "public.audio" } }
                });

                
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select Audio",
                    FileTypes = audioTypes
                });

                if (result != null)
                {
                    if (IsTooLarge(result, MaxAudioBytes))
                    {
                        await _dialogService.ShowAlert("Too large", "Choose an audio file under 50 MB.");
                        return;
                    }

                    IsBusy = true;
                    using var stream = await result.OpenReadAsync();

                    var uploadedAudio = await _dataService.UploadFile(stream, result.FileName, "audio-files");

                    if (_left)   // the user left the page while the file was uploading
                    {
                        await TryDeleteAsync("audio-files", uploadedAudio.Path);
                        return;
                    }

                    var oldPath = NewAudioPath;          // the audio picked earlier, if any
                    NewAudioPath = uploadedAudio.Path;
                    NewAudioUrl = uploadedAudio.PublicUrl;

                    await TryDeleteAsync("audio-files", oldPath);   // it was replaced, so remove it
                }
            }
            catch
            {
                

                await _dialogService.ShowAlert(
                    "Whoops...", 
                    "Unable to load the audio. Did you choose a valid file?"
                    );
            }
            finally 
            {
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task PickImage()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select Image",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    if (IsTooLarge(result, MaxImageBytes))
                    {
                        await _dialogService.ShowAlert("Too large", "Choose an image under 5 MB.");
                        return;
                    }

                    IsBusy = true;
                    using var stream = await result.OpenReadAsync();

                    var uploadedImage = await _dataService.UploadFile(stream, result.FileName, "images");

                    if (_left)
                    {
                        await TryDeleteAsync("images", uploadedImage.Path);
                        return;
                    }

                    var oldPath = NewImagePath;
                    NewImagePath = uploadedImage.Path;
                    NewImageUrl = uploadedImage.PublicUrl;

                    await TryDeleteAsync("images", oldPath);
                }
            }    
            catch
            {
                await _dialogService.ShowAlert(
                    "Whoops...", 
                    "Unable to load the picture. Did you choose a valid file (must be an image file)"
                    );
            }
            finally
            {
                IsBusy = false;
            }
            
        }

        // ** Why private? **
        // ** This response is (almost) generated - Don't know if it's correct **
        // Because we don't want this method to be accessible from outside the class.
        // It's only meant to be called by the UI when the user clicks a button or something like that.
        // In Shaa Allah the code will then be organized and maintainable, by making it private, 
        // so we can ensure that it can only be called from within the class, 
        [RelayCommand]
        private async Task AddAudio()
        {
            var userId = _authService.CurrentUserId();


            if (string.IsNullOrWhiteSpace(userId))
            {
                await _dialogService.ShowAlert(
                    "Whoops...", 
                    "Sorry, you need to have an account to upload audios. It's free to sign up!"
                    );

                return;
            }

            if (string.IsNullOrWhiteSpace(NewAudioName) || string.IsNullOrWhiteSpace(NewAudioUrl) || string.IsNullOrWhiteSpace(NewImageUrl))
            {
                await _dialogService.ShowAlert("Something missing..", "Did you upload both an image and audio file?");
                return;
            }

            try
            {

                IsBusy = true; 

                AudioInsert audio = new AudioInsert()
                {
                    AudioName = NewAudioName,

                    ImageUrl = NewImageUrl,
                    ImagePath = NewImagePath,

                    AudioUrl = NewAudioUrl,
                    AudioPath = NewAudioPath,

                    AdminId = userId
                };

                await _dataService.AddAudio(audio);
                _saved = true;

            }
            catch
            {
                await TryDeleteAsync("audio-files", NewAudioPath);   
                await TryDeleteAsync("images", NewImagePath);

                
                NewAudioPath = NewAudioUrl = NewImagePath = NewImageUrl = string.Empty;


                await _dialogService.ShowAlert("Error", "Something didn't work, try again");
                return;
            }
            finally
            {
                IsBusy = false;
            }

            try
            {
                // ** (the following comment is "almost" auto generated) **
                // Navigate back to the previous page (LibraryViewModel) just like pressing the back button 
                await _navigationService.GoBackAsync();
            }
            catch
            {
                await _dialogService.ShowAlert("An error occured, but audio is saved...", "Go back to see it in library");
            }


        }

    }
}
