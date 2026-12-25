using NoorSound.ViewModels.Playlists;

namespace NoorSound.Views.Playlists;

public partial class PlaylistPage : ContentPage
{
    private readonly PlaylistViewModel _vm;

    public PlaylistPage(PlaylistViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // Called when the page appears, loads the audios of the playlist that was tapped
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadPlaylistAudiosCommand.ExecuteAsync(null);
    }

    // ------- Layout: phone or wide -------

    // From this width on, the star stands left of the list instead of above it (same as on Home)
    private const double WideFrom = 720;

    // On very wide windows the content stays in the middle and doesn't get wider than this
    private const double MaxContentWidth = 1120;

    private bool _isWide;

    // Runs when the page gets its size, when the phone turns and when the window is resized
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        var width = PageRoot.Width;
        if (width <= 0) return;

        _isWide = width >= WideFrom;

        // Same free space left and right
        var side = Math.Max(_isWide ? 32 : 20, (width - MaxContentWidth) / 2);
        PageRoot.Padding = new Thickness(side, 0);

        TopHero.IsVisible = !_isWide;
        SideHeroScroll.IsVisible = _isWide;

        if (_isWide)
        {
            var sideWidth = Math.Min((width - side * 2) * 0.36, 400);
            SideColumn.Width = sideWidth;
            PageRoot.ColumnSpacing = 64;

            // Smaller on a phone that is held sideways, so the name stays in sight
            var starSize = Math.Clamp(PageRoot.Height * 0.6, 140, Math.Min(sideWidth, 360));
            SideHero.SetSizes(starSize, PageRoot.Height < 440 ? 24 : 38);

            // 32 lines the first cover up with the top of the star
            ListTop.Padding = new Thickness(0, 32, 0, 0);
            LoadingRows.Margin = new Thickness(0, 8, 0, 0);
            Message.Margin = new Thickness(0, 72, 0, 0);
            Title = string.Empty;
        }
        else
        {
            SideColumn.Width = 0;
            PageRoot.ColumnSpacing = 0;

            ListTop.Padding = new Thickness(0, 0, 0, 16);
            LoadingRows.Margin = new Thickness(0, 24, 0, 0);
            Message.Margin = new Thickness(0, 24, 0, 0);
        }
    }

    // Phone: when the big name has scrolled away, the bar at the top shows it instead.
    // Before that the bar stays empty, so the name is never on screen twice.
    private void OnListScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        var title = !_isWide && e.FirstVisibleItemIndex >= 1 ? _vm.PlaylistName : string.Empty;

        if (Title != title)
        {
            Title = title;
        }
    }
}
