// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using NoorSound.Services;
using NoorSound.ViewModels.NavigationBar;
using NoorSound.ViewModels.AudioPlay;
using NoorSound.ViewModels.Playlists;
using NoorSound.ViewModels.Auth;
using NoorSound.Views.NavigationBar;
using NoorSound.Views.Playlists;
using NoorSound.Views.AudioPlay;
using NoorSound.Views.Auth;

using NoorSound.Confiq;
using NoorSound.Services.Interfaces;
using NoorSound.Controls;
namespace NoorSound
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: true)
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    // Midnight Gold theme: serif headings + Arabic script
                    fonts.AddFont("NoorSerif-SemiBold.ttf", "SerifSemibold");
                    fonts.AddFont("NoorSerif-Bold.ttf", "SerifBold");
                    fonts.AddFont("Amiri-Regular.ttf", "AmiriRegular");
                    fonts.AddFont("Amiri-Bold.ttf", "AmiriBold");
                });

            // Native border/underline off for BorderlessEntry (Login fields)
            BorderlessEntry.Register();

            // In Shaa Allah these are the following steps that the program will start with:

            // configure Supabase
            var url = SupabaseConfiq.SUPABASE_URL;
            var key = SupabaseConfiq.SUPABASE_KEY;

            builder.Services.AddSingleton(provider =>
            {
                var options = new Supabase.SupabaseOptions
                {
                    // Auto login: remember the session between app starts (see SessionStore.cs)
                    SessionHandler = new SessionStore(),
                    // Refresh the login token automatically, so the user stays logged in
                    AutoRefreshToken = true
                };

                return new Supabase.Client(url, key, options);
            });


            // adding ViewModels
            builder.Services.AddSingleton<IPlayerService, PlayerService>();
            builder.Services.AddSingleton<AudioPlayerViewModel>();
            builder.Services.AddTransient<PlaylistViewModel>();
            

            builder.Services.AddTransient<AddAudioViewModel>();
            builder.Services.AddTransient<AddPlaylistViewModel>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            
            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<LibraryViewModel>();
            builder.Services.AddSingleton<SearchViewModel>();
            

            // adding Views
            builder.Services.AddTransient<AudioPlayerPage>();
            builder.Services.AddTransient<PlaylistPage>();

            builder.Services.AddTransient<AddAudioPage>();
            builder.Services.AddTransient<AddPlaylistPage>();
            


            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<SignUpPage>();
            builder.Services.AddTransient<ProfilePage>();

            builder.Services.AddSingleton<HomePage>();    
            builder.Services.AddSingleton<LibraryPage>();
            builder.Services.AddSingleton<SearchPage>();    


            // adding Services
            builder.Services.AddSingleton<IDataService, DataService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<IStartupService, StartupService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();


            // adding Shell
            builder.Services.AddSingleton<AppShell>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}