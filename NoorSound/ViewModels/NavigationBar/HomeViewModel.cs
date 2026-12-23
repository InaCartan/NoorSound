using NoorSound.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoorSound.ViewModels.AudioPlay;
using NoorSound.Models.Audio;
using NoorSound.Models.Playlist;
using NoorSound.Services.Interfaces;
using NoorSound.Views.Playlists;
using System.Collections.ObjectModel;


namespace NoorSound.ViewModels.NavigationBar
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        // How many cards a shelf shows at most ("See all" opens the Library with everything)
        private const int ShelfSize = 12;

        // In Shaa Allah, ObservableCollection is used to update the ui if a change happens
        // (gives notification when items get added or removed). 
        // The audios after the featured one and the 4 latest (the "More to listen to" shelf)
        public ObservableCollection<Audio> MoreAudios { get; } = new();

        // The newest audio, shown big at the top
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FeaturedButtonText))]
        [NotifyPropertyChangedFor(nameof(FeaturedButtonIcon))]
        public partial Audio? FeaturedAudio { get; set; }

        // The next 4 newest audios (the "Recently added" list)
        public ObservableCollection<Audio> LatestAudios { get; } = new();

        // The newest playlists (the "Playlists" shelf)
        public ObservableCollection<Playlist> Playlists { get; } = new();

        // True while the user pulls down to refresh (used by the RefreshView in HomePage.xaml)
        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }

        // ------- What the page shows (display only) -------

        // True while the very first load is running, so the page shows grey placeholders
        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        // True when loading worked, but there are no audios yet
        [ObservableProperty]
        public partial bool ShowEmpty { get; set; }

        // True when loading failed and there is nothing on screen to fall back to
        [ObservableProperty]
        public partial bool ShowError { get; set; }

        private bool HasContent => FeaturedAudio is not null || Playlists.Count > 0;

        // The page uses this to mark the audio that is in the player
        public AudioPlayerViewModel Player => _player;

        private bool IsFeaturedPlaying =>
            _player.IsPlaying && FeaturedAudio is not null && _player.CurrentAudio?.Id == FeaturedAudio.Id;

        public string FeaturedButtonText => IsFeaturedPlaying ? "Now playing" : "Play";

        public string FeaturedButtonIcon => IsFeaturedPlaying ? "ic_playing_dark.png" : "ic_play_dark.png";

        private readonly AudioPlayerViewModel _player;

        public HomeViewModel(
            IDataService dataService, 
            IDialogService dialogService, 
            INavigationService navigationService,
            AudioPlayerViewModel player)
        {
            _dataService = dataService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            _player = player;

            // Both ViewModels live as long as the app, so there is no need to unsubscribe
            _player.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(AudioPlayerViewModel.IsPlaying)
                    or nameof(AudioPlayerViewModel.CurrentAudio))
                {
                    OnPropertyChanged(nameof(FeaturedButtonText));
                    OnPropertyChanged(nameof(FeaturedButtonIcon));
                }
            };
        }

        [RelayCommand]
        public async Task LoadHome()
        {
            // Placeholders only when the page is still bare; otherwise the old content stays visible
            if (!HasContent)
            {
                ShowEmpty = false;
                ShowError = false;
                IsLoading = true;
            }

            try
            {
                // Fetch everything first, so a failed load doesn't wipe what is already on screen
                var audios = (await _dataService.GetAudios()).ToList();
                var playlists = (await _dataService.GetPlaylists()).ToList();

                MoreAudios.Clear();
                LatestAudios.Clear();
                Playlists.Clear();

                // GetAudios is already sorted newest first.
                // The newest one goes at the top, the next 4 in the list and the rest in the shelf
                // (so nothing shows twice).
                FeaturedAudio = audios.FirstOrDefault();

                foreach (var audio in audios.Skip(1).Take(4))
                {
                    LatestAudios.Add(audio);
                }

                foreach (var audio in audios.Skip(5).Take(ShelfSize))
                {
                    MoreAudios.Add(audio);
                }

                foreach (var playlist in playlists.Take(ShelfSize))
                {
                    Playlists.Add(playlist);
                }

                ShowError = false;
                ShowEmpty = FeaturedAudio is null;
            }
            catch
            {
                // Nothing on screen yet: the page itself explains it, with a "Try again" button.
                // Otherwise keep the old content and tell the user in an alert.
                if (!HasContent)
                {
                    ShowError = true;
                }
                else
                {
                    await _dialogService.ShowAlert("Error", "Unable to load audios, try to refresh page");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }


        // Pull-to-refresh
        [RelayCommand]
        private async Task Refresh()
        {
            try
            {
                await LoadHome();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        // In Shaa Allah ta'ala, this func navigates to PlaylistPage (same like in LibraryViewModel)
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



        // In Shaa Allah ta'ala, this func navigates to AudioPlayerPage
        [RelayCommand]
        private async Task NavAudioPlayerPage(Audio? audio)
        {
            if (audio is null) return;

            await _player.PlayAndExpandAsync(audio);
        }

        // In Shaa Allah ta'ala, this func navigates to the Library tab ("See all" links)
        [RelayCommand]
        private async Task NavLibrary()
        {
            await _navigationService.GoToAsync(AppRoutes.Library);
        }

        // In Shaa Allah ta'ala, this func navigates to ProfilePage
        [RelayCommand]
        private async Task NavProfilePage()
        {
            await _navigationService.GoToAsync(AppRoutes.Profile);
        }
    }
}

