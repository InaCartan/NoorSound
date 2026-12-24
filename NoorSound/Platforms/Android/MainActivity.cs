using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace NoorSound
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTask, ResizeableActivity = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // The app is dark-only (Midnight Gold), so the status bar and navigation bar
            // icons must be light, otherwise the clock / wifi / battery are invisible.
            if (Window is not null)
            {
                var insets = WindowCompat.GetInsetsController(Window, Window.DecorView);
                insets.AppearanceLightStatusBars = false;
                insets.AppearanceLightNavigationBars = false;
            }
        }
    }
}
