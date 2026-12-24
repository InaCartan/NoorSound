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

        _vm.PropertyChanged += OnViewModelChanged;
    }

    // ------- Layout: phone or wide -------

    // From this width on, the text stands left of the cover instead of on it
    private const double WideFrom = 720;

    // On very wide windows the content stays in the middle and doesn't get wider than this
    private const double MaxContentWidth = 1120;

    // Runs when the page gets its size, when the phone turns and when the window is resized
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        var width = PageRoot.Width;
        if (width <= 0) return;

        var isWide = width >= WideFrom;

        // Same free space left and right for every part of the page
        var side = Math.Max(isWide ? 32 : 20, (width - MaxContentWidth) / 2);
        var padding = new Thickness(side, 0);

        HeaderRow.Padding = padding;
        HeroText.Padding = padding;
        LatestSection.Padding = padding;
        PlaylistsHeader.Padding = padding;
        MoreHeader.Padding = padding;
        LoadingRows.Padding = padding;

        // The shelves scroll to the edge of the screen, so only their content gets the space
        PlaylistsShelf.Padding = padding;
        MoreShelf.Padding = padding;

        if (isWide)
        {
            // Cover on the right, text in the middle of the free space on the left
            HeroArt.WidthRequest = Math.Min(width * 0.44, 640);
            // Lower on a phone that is held sideways, so the list below stays in sight
            HeroArt.HeightRequest = Math.Clamp(PageRoot.Height * 0.7, 280, 460);
            HeroArt.HorizontalOptions = LayoutOptions.End;

            HeroText.Margin = new Thickness(0, 64, 0, 0);
            HeroText.VerticalOptions = LayoutOptions.Center;
            HeroText.HorizontalOptions = LayoutOptions.Start;
            HeroText.WidthRequest = side + Math.Min(width * 0.5, 580);
            HeroText.Padding = new Thickness(side, 0, 0, 0);
            FeaturedTitle.TextSize = 44;
        }
        else
        {
            // Square cover over the full width; the text starts on its dark lower part
            HeroArt.WidthRequest = width;
            HeroArt.HeightRequest = width;
            HeroArt.HorizontalOptions = LayoutOptions.Center;

            HeroText.Margin = new Thickness(0, width * 0.815, 0, 0);
            HeroText.VerticalOptions = LayoutOptions.Start;
            HeroText.HorizontalOptions = LayoutOptions.Fill;
            HeroText.WidthRequest = -1;   // -1 means: no fixed width
            FeaturedTitle.TextSize = 30;
        }

        HeroSideFade.IsVisible = isWide;
    }

    // ------- Motion -------

    // When the first load is done, the content fades in softly instead of jumping on screen
    private async void OnViewModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(HomeViewModel.IsLoading) || _vm.IsLoading) return;

        try
        {
            HeroText.Opacity = 0;
            Sections.Opacity = 0;

            await Task.WhenAll(
                HeroText.FadeToAsync(1, 250, Easing.CubicOut),
                Sections.FadeToAsync(1, 250, Easing.CubicOut));
        }
        catch
        {
            // An animation glitch must never hide the page
            HeroText.Opacity = 1;
            Sections.Opacity = 1;
        }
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
