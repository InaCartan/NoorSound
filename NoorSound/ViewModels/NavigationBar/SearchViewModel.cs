// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoorSound.Models.Audio;
using NoorSound.Models.Playlist;
using NoorSound.Services.Interfaces;
using NoorSound.ViewModels.AudioPlay;
using NoorSound.Views.Playlists;
using System.Collections.ObjectModel;

namespace NoorSound.ViewModels.NavigationBar
{
    public partial class SearchViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;
        private readonly AudioPlayerViewModel _player;

        // Everything loaded from the database. The search filters these in memory.
        private List<Audio> _allAudios = new();
        private List<Playlist> _allPlaylists = new();

        // The results shown on the page
        public ObservableCollection<Audio> Audios { get; } = new();
        public ObservableCollection<Playlist> Playlists { get; } = new();

        // The text in the search box. Every change runs the search again.
        [ObservableProperty]
        public partial string SearchText { get; set; } = string.Empty;

        // Which part of the page is visible
        [ObservableProperty]
        public partial bool HasQuery { get; set; }

        [ObservableProperty]
        public partial bool HasAudioResults { get; set; }

        [ObservableProperty]
        public partial bool HasPlaylistResults { get; set; }

        [ObservableProperty]
        public partial bool HasNoResults { get; set; }

        public SearchViewModel(
            IDataService dataService,
            IDialogService dialogService,
            INavigationService navigationService,
            AudioPlayerViewModel player)
        {
            _dataService = dataService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            _player = player;
        }

        // In Shaa Allah, loads all audios and playlists (called when the page appears)
        public async Task LoadData()
        {
            try
            {
                // Fetch first, so a failed load keeps what is already there
                var audios = (await _dataService.GetAudios()).ToList();
                var playlists = (await _dataService.GetPlaylists()).ToList();

                _allAudios = audios;
                _allPlaylists = playlists;

                ApplyFilter();
            }
            catch
            {
                await _dialogService.ShowAlert("Error", "Unable to load audios for search, please try again");
            }
        }

        partial void OnSearchTextChanged(string value) => ApplyFilter();

        // Matches the text against the audio name, the reciter (admin) name and the playlist name.
        // Not case sensitive.
        private void ApplyFilter()
        {
            var query = SearchText?.Trim() ?? string.Empty;

            Audios.Clear();
            Playlists.Clear();

            HasQuery = query.Length > 0;

            if (HasQuery)
            {
                foreach (var audio in _allAudios.Where(a =>
                             Matches(a.AudioName, query) || Matches(a.Admin?.Name, query)))
                {
                    Audios.Add(audio);
                }

                foreach (var playlist in _allPlaylists.Where(p =>
                             Matches(p.PlaylistName, query) || Matches(p.Admin?.Name, query)))
                {
                    Playlists.Add(playlist);
                }
            }

            HasAudioResults = Audios.Count > 0;
            HasPlaylistResults = Playlists.Count > 0;
            HasNoResults = HasQuery && !HasAudioResults && !HasPlaylistResults;
        }

        private static bool Matches(string? text, string query) =>
            !string.IsNullOrEmpty(text) && text.Contains(query, StringComparison.OrdinalIgnoreCase);

        // Clears the search box (the "x" button)
        [RelayCommand]
        private void ClearSearch()
        {
            SearchText = string.Empty;
        }

        // In Shaa Allah ta'ala, plays the tapped audio and opens the player (same as HomePage)
        [RelayCommand]
        private async Task PlayAudio(Audio? audio)
        {
            if (audio is null) return;

            await _player.PlayAndExpandAsync(audio);
        }

        // In Shaa Allah ta'ala, opens the tapped playlist (same as HomePage)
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
    }
}
