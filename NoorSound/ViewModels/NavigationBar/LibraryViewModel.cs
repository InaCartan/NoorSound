// ** Bismi Illah Ar-Rahmaan Ar-Raheem ** \\

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoorSound.Views;
using NoorSound.Services;
using System.Collections.ObjectModel;
using NoorSound.Services.Interfaces;
using NoorSound.Models.AudioPlayer;

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-maccatalyst)', Before:
=======
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-windows10.0.19041.0)', Before:
=======
using NoorSound.Models.Playlist.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-android)', Before:
=======
using NoorSound.Models.Playlist;
>>>>>>> After
using NoorSound.Models.Playlist.Playlist.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist;


namespace NoorSound.ViewModels
{
    public partial class LibraryViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;


        // In Shaa Allah, ObservableCollection is used to update the ui if a change happens
        // (gives notification when items get added or removed). 
        public ObservableCollection<Audio> Audios { get; set; } = new ObservableCollection<Audio>();

        public ObservableCollection<Playlist> Playlists { get; } = new();


        public LibraryViewModel(
            IDataService dataService, 
            IAuthService authService, 
            INavigationService navigationService,
            IDialogService dialogService)
        {
            _dataService = dataService;
            _authService = authService;
            _navigationService = navigationService;
            _dialogService = dialogService;
        }




        [RelayCommand]
        public async Task LoadAudios()
        {
            try
            {
                Audios.Clear(); 

                var userId = _authService.CurrentUserId();

                var allAudios = await _dataService.GetAudios();

                var myAudios = allAudios.Where(a => a.AdminId == userId);

                if (myAudios.Any())
                {
                    foreach (var audio in myAudios)
                    {
                        Audios.Add(audio);
                    }
                }
                else { 
                    // Error message
                }
            }

            catch
            {
                await _dialogService.ShowAlert("Error", "Unable to load audios, try to refresh page");
            }
        }


        [RelayCommand]
        private async Task DeleteAudio(Audio audio)
        {
            bool confirmed = await _dialogService.ShowConfirmation(
             "Delete",
             $"Are you sure you want to remove \"{audio.AudioName}\"?");


            if (confirmed)
            {
                try
                {
                    await _dataService.DeleteAudio(audio.Id);
                    await LoadAudios(); // In Shaa Allah, this function refresh the list after a deletion
                }
                catch 
                {
                    await _dialogService.ShowAlert("Error", "Unable to delete audio. Try one more time.");
                }
            }

        }

        public async Task LoadPlaylists()
        {
            try
            {
                // Fetch first, so a failed load doesn't wipe the list
                var playlists = await _dataService.GetPlaylists();

                Playlists.Clear();
                foreach (var playlist in playlists)
                {
                    Playlists.Add(playlist);
                }
            }
            catch
            {
                await _dialogService.ShowAlert("Whoops...", "Unable to load your playlists");
            }
        }

        [RelayCommand]
        private async Task OpenPlaylist(Playlist? playlist)
        {
            if (playlist is null) return;

            await _navigationService.GoToAsyncWithObject(
                nameof(PlaylistPage),
                new Dictionary<string, object>
                {
                    ["playlistId"] = playlist.Id,
                    ["playlistName"] = playlist.PlaylistName
                });
        }



        // In Shaa Allah ta'ala, this func navigates to AddAudioPage
        [RelayCommand]
        private async Task NavToAddAudioPage()
        {
            try
            {

                await _navigationService.GoToAsync(AppRoutes.AddAudio);
            } 
            catch (Exception ex)
            {
                await _dialogService.ShowAlert("Exception message", ex.Message);
            }
        }


        // In Shaa Allah ta'ala, this func navigates to AddPlaylistPage
        [RelayCommand]
        private async Task NavToAddPlaylistPage()
        {
            try 
            { 
                await _navigationService.GoToAsync(AppRoutes.AddPlaylist);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlert("Exception message", ex.Message);
            }
        }

    }
}

