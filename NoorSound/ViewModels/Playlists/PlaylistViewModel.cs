using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoorSound.Models.Audio;
using NoorSound.Services.Interfaces;
using NoorSound.ViewModels.AudioPlay;
using System.Collections.ObjectModel;

namespace NoorSound.ViewModels.Playlists
{
    
    public partial class PlaylistViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Audio> Audios { get; set; } = new ObservableCollection<Audio>();

        [ObservableProperty]
        public partial string PlaylistName { get; set; } = string.Empty;

        // Which playlist to show (passed in when navigating to this page)
        [ObservableProperty]
        public partial long PlaylistId { get; set; }

        // ------- What the page shows (display only) -------

        // True while the very first load is running, so the page shows grey placeholders
        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        // True when loading worked, but the playlist has no audios
        [ObservableProperty]
        public partial bool ShowEmpty { get; set; }

        // True when loading failed and there is nothing on screen to fall back to
        [ObservableProperty]
        public partial bool ShowError { get; set; }

        // "8 audios" under the title. Empty while there is nothing to count
        [ObservableProperty]
        public partial string CountText { get; set; } = string.Empty;

        // The page uses this to mark the audio that is in the player
        public AudioPlayerViewModel Player { get; }

        public PlaylistViewModel(
            IDataService dataService,
            IAuthService authService,
            IDialogService dialogService,
            INavigationService navigationService,
            AudioPlayerViewModel player)
        {
            _dataService = dataService;
            _authService = authService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            Player = player;
        }

        [RelayCommand]
        public async Task LoadPlaylistAudios()
        {
            // Placeholders only when the page is still bare; otherwise the old content stays visible
            if (Audios.Count == 0)
            {
                ShowEmpty = false;
                ShowError = false;
                IsLoading = true;
            }

            try
            {
                // Fetch first, so a failed load doesn't wipe the list
                var audios = await _dataService.GetAudiosInPlaylist(PlaylistId);

                Audios.Clear();
                foreach (var audio in audios)
                {
                    Audios.Add(audio);
                }

                CountText = Audios.Count switch
                {
                    0 => string.Empty,
                    1 => "1 audio",
                    _ => $"{Audios.Count} audios"
                };

                ShowError = false;
                ShowEmpty = Audios.Count == 0;
            }
            catch
            {
                // Nothing on screen yet: the page itself explains it, with a "Try again" button.
                // Otherwise keep the old content and tell the user in an alert.
                if (Audios.Count == 0)
                {
                    ShowEmpty = false;
                    ShowError = true;
                }
                else
                {
                    await _dialogService.ShowAlert("Error", "Something didn't work, try again");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("playlistId", out var id) &&
                long.TryParse(id?.ToString(), out var playlistId))
            {
                PlaylistId = playlistId;
            }

            if (query.TryGetValue("playlistName", out var name))
            {
                PlaylistName = name?.ToString() ?? string.Empty;
            }
        }
    }
}