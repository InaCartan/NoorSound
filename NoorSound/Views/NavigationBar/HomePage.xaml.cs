// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\
using NoorSound.Services.Interfaces;
using NoorSound.ViewModels.NavigationBar;


namespace NoorSound.Views.NavigationBar;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _vm;

    public HomePage(HomeViewModel vm, IPlayerService player)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;

        // The hidden MediaElement in HomePage.xaml is the one and only player of the app.
        // PlayerService controls it, so the audio keeps playing on all pages.
        player.Attach(MediaHost);
    }

    // In Shaa Allah, this func is called when this page appears, and loads the audios and playlists,
    // - thus refreshing the page.
    // LoadHome handles its own errors, so this async void can't crash the app.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadHome();
    }

    // Small "press" pulse on a tapped card, so the user sees the tap registered.
    // The card's Command still does the real work (navigation / playing).
    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not VisualElement card) return;

        try
        {
            await card.ScaleToAsync(0.95, 70, Easing.CubicOut);
            await card.ScaleToAsync(1.0, 90, Easing.CubicIn);
        }
        catch
        {
            // An animation glitch must never crash the app
            card.Scale = 1;
        }
    }
}
