// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

namespace NoorSound.Views.Playlists;

// Only looks live here; the texts come from PlaylistViewModel.
public partial class PlaylistHeroView : ContentView
{
    private bool _hasLitUp;

    public PlaylistHeroView()
    {
        InitializeComponent();
    }

    // PlaylistPage calls this when it knows how much room there is
    public void SetSizes(double starSize, double titleSize)
    {
        Star.WidthRequest = starSize;
        Star.HeightRequest = starSize;
        NameLabel.TextSize = titleSize;
    }

    // The star lights up once, when the page opens
    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (_hasLitUp) return;
        _hasLitUp = true;

        try
        {
            Star.Opacity = 0;
            Star.Scale = 0.94;

            await Task.WhenAll(
                Star.FadeToAsync(1, 300, Easing.CubicOut),
                Star.ScaleToAsync(1, 300, Easing.CubicOut));
        }
        catch
        {
            // An animation glitch must never hide the star
            Star.Opacity = 1;
            Star.Scale = 1;
        }
    }
}
