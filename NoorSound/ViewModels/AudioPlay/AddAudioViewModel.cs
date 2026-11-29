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



        private static bool IsTooLarge(FileResult file, long maxBytes)
        {
            // The picker gives a real file path, so the size can be read without loading the file.
            // The picker is the screen the user sees when they tap "Choose file"
            if (!string.IsNullOrEmpty(file.FullPath) && File.Exists(file.FullPath))
                return new FileInfo(file.FullPath).Length > maxBytes;

            // size unknown, then In Shaa Allah ta'ala the supabase bucket will handle the size limit.
            return false;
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

                    // In Shaa Allah, IsBusy = true, UI shows loading icon - IsBusy = false, loading icon dissaperes.
                    // In Shaa Allah, the variable is used in a XAML file
                    IsBusy = true;

                    // ** (almost) Auto generated comment **
                    // In Shaa Allah, this will open the selected audio file as a stream,
                    // that can be uploaded to Supabase using the UploadFile method
                    using var stream = await result.OpenReadAsync(); 

                    var uploadedAudio = await _dataService.UploadFile(stream, result.FileName, "audio-files");

                    NewAudioPath = uploadedAudio.Path;
                    NewAudioUrl = uploadedAudio.PublicUrl;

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
                        await _dialogService.ShowAlert("Too large", "Choose an image file under 5 MB.");
                        return;
                    }

                    IsBusy = true;

                    using var stream = await result.OpenReadAsync();

                    var uploadedImage = await _dataService.UploadFile(stream, result.FileName, "images");
                    NewImagePath = uploadedImage.Path;
                    NewImageUrl = uploadedImage.PublicUrl;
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

            if (string.IsNullOrWhiteSpace(NewAudioName) || string.IsNullOrWhiteSpace(NewAudioUrl))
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

            }
            catch
            {
                // Image and Audio files may be uploaded to Supabase storage, while nothing has been added to audio table in database.
                // In Shaa Allah ta'ala, thus these two types of files (Image & Audio) needs to be deleted from Supabase storage.
                if (!string.IsNullOrWhiteSpace(NewAudioPath))
                {
                    await _dataService.DeleteFileFromStorage("audio-files", NewAudioPath);
                }

                if (!string.IsNullOrWhiteSpace(NewImagePath))
                {
                    await _dataService.DeleteFileFromStorage("images", NewImagePath);
                }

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
