using NoorSound.Services;
using NoorSound.Services.Interfaces;
using NoorSound.ViewModels.AudioPlay;
using NoorSound.Views.AudioPlay;
using NoorSound.Views.Playlists;
using NoorSound.Views.Auth;

namespace NoorSound
{
    public partial class AppShell : Shell
    {

        private readonly IAuthService _authService;
        

        public AppShell(IAuthService authService)
        {
            InitializeComponent();

            _authService = authService;

            Routing.RegisterRoute(AppRoutes.AddAudio, typeof(AddAudioPage));
            Routing.RegisterRoute(AppRoutes.AddPlaylist, typeof(AddPlaylistPage));

            Routing.RegisterRoute(AppRoutes.AudioPlayer, typeof(AudioPlayerPage));
            Routing.RegisterRoute(nameof(PlaylistPage), typeof(PlaylistPage));
            
            Routing.RegisterRoute(AppRoutes.Profile, typeof(ProfilePage));
        }

        

        public async Task InitializeAsync()
        {
            
            if (_authService.CurrentUser() == null)
            {
                FlyoutBehavior = FlyoutBehavior.Disabled;
                await GoToAsync(AppRoutes.Login); 
            }
            else
            {
                // Disabled (not Flyout): the app uses the bottom tabs, no side menu.
                // Same as after a normal login, so auto login looks identical.
                FlyoutBehavior = FlyoutBehavior.Disabled;
                await GoToAsync(AppRoutes.Home);
            }
            
        }

        protected override bool OnBackButtonPressed()
        {
            var player = Handler?.MauiContext?.Services.GetService<AudioPlayerViewModel>();

            if (player is { IsPlayerExpanded: true })
            {
                player.CollapsePlayerCommand.Execute(null);
                return true;   // handled: back only closes the player
            }

            return base.OnBackButtonPressed();
        }
    }
}
