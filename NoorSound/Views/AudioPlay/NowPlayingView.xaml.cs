// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using System.ComponentModel;
using NoorSound.ViewModels.AudioPlay;

namespace NoorSound.Views.AudioPlay;

// The inside of the full player. Only layout and small animations live here;
// everything about the audio itself comes from AudioPlayerViewModel.
public partial class NowPlayingView : ContentView
{
    // Height of the arch compared to its width (the size of player_arch.svg: 428 / 360)
    private const double ArchRatio = 428.0 / 360.0;

    private AudioPlayerViewModel? _vm;
    private bool _isWide;

    public NowPlayingView()
    {
        InitializeComponent();
    }


    // ------- Following the player -------

    // The ViewModel lives as long as the app. So this view only listens while it is on screen,
    // otherwise closed pages would stay in memory.
    private void OnLoaded(object? sender, EventArgs e) => StartListening();

    private void OnUnloaded(object? sender, EventArgs e) => StopListening();

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        if (IsLoaded)
        {
            StartListening();
        }
    }

    private void StartListening()
    {
        StopListening();

        _vm = BindingContext as AudioPlayerViewModel;

        if (_vm is null) return;

        _vm.PropertyChanged += OnVmPropertyChanged;

        ShowPlayingState(animate: false);
        UpdateText();
    }

    private void StopListening()
    {
        if (_vm is null) return;

        _vm.PropertyChanged -= OnVmPropertyChanged;
        _vm = null;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AudioPlayerViewModel.IsPlaying))
        {
            ShowPlayingState(animate: true);
        }
        else if (e.PropertyName == nameof(AudioPlayerViewModel.CurrentAudio))
        {
            UpdateText();
        }
    }

    // Playing: the lamp in the arch is lit and the cover is full size.
    // Paused:  the light goes out and the cover steps back a little.
    private void ShowPlayingState(bool animate)
    {
        var isPlaying = _vm?.IsPlaying == true;
        var light = isPlaying ? 1.0 : 0.0;
        var scale = isPlaying ? 1.0 : 0.94;

        if (animate)
        {
            // On purpose not awaited: both run at the same time
            _ = ArchLight.FadeToAsync(light, 300, Easing.CubicOut);
            _ = Cover.ScaleToAsync(scale, 300, Easing.CubicOut);
        }
        else
        {
            ArchLight.Opacity = light;
            Cover.Scale = scale;
        }
    }


    // ------- Layout -------

    private void OnViewSizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;

        var isWide = Width > Height;

        if (isWide != _isWide)
        {
            _isWide = isWide;

            if (isWide)
            {
                // Two equal columns: arch | title and controls
                Root.RowDefinitions = [new RowDefinition(GridLength.Star)];
                Root.ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)];
            }
            else
            {
                // One column: the controls take what they need, the arch gets the rest
                Root.RowDefinitions = [new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)];
                Root.ColumnDefinitions = [new ColumnDefinition(GridLength.Star)];
            }

            Grid.SetRow(Details, isWide ? 0 : 1);
            Grid.SetColumn(Details, isWide ? 1 : 0);
        }

        // Without a limit the slider would run across the whole window on desktop
        var rootWidth = Math.Min(Width, Root.MaximumWidthRequest);
        Details.WidthRequest = isWide
            ? Math.Min(460, (rootWidth - Root.ColumnSpacing) / 2 - 24)
            : Math.Min(480, rootWidth - 48);

        UpdateText();
    }

    // Makes the arch as big as the free space allows. All parts are a share of its width,
    // so the Bismillah and the cover always keep their place inside the arch.
    private void OnStageSizeChanged(object? sender, EventArgs e)
    {
        if (Stage.Width <= 48 || Stage.Height <= 0) return;

        var maxWidth = _isWide ? 460 : 420;
        var width = Math.Floor(Math.Min(maxWidth, Math.Min(Stage.Width - 48, Stage.Height / ArchRatio)));
        var height = width * ArchRatio;

        Arch.WidthRequest = width;
        Arch.HeightRequest = height;

        Pattern.WidthRequest = Math.Min(Stage.Width, width * 1.5);
        Pattern.HeightRequest = Math.Min(Stage.Height, height * 1.12);

        Bismillah.Margin = new Thickness(0, width * 0.10, 0, 0);
        Bismillah.HeightRequest = width * 0.21;
        Bismillah.FontSize = width * 0.064;

        Cover.WidthRequest = width * 0.8;
        Cover.HeightRequest = width * 0.8;
        Cover.Margin = new Thickness(0, 0, 0, width * 0.09);

        CoverLogo.WidthRequest = width * 0.4;
        CoverLogo.HeightRequest = width * 0.4;
    }


    // ------- Text -------

    // Sizes and aligns the title for this layout. Arabic titles get the Amiri font
    // (the serif font has no Arabic letters), a bit more size, and run from right to left.
    private void UpdateText()
    {
        var audio = _vm?.CurrentAudio;
        var isArabic = IsArabic(audio?.AudioName);

        // Wide but low is a phone on its side: there is no room for a big title
        var isLow = Height < 480;
        var size = _isWide ? (isLow ? 24 : 34) : 26;

        TitleLabel.FontSize = isArabic ? size + 4 : size;
        TitleLabel.MaxLines = _isWide && !isLow ? 3 : 2;
        TitleLabel.FontFamily = isArabic ? "AmiriBold" : "SerifSemibold";
        TitleLabel.FlowDirection = isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        // In right-to-left text "End" is the left side, so on desktop every title starts above the slider's left edge
        TitleLabel.HorizontalTextAlignment = !_isWide ? TextAlignment.Center
            : isArabic ? TextAlignment.End
            : TextAlignment.Start;

        var isUploaderArabic = IsArabic(audio?.Admin?.Name);

        UploaderLabel.FontFamily = isUploaderArabic ? "AmiriRegular" : "OpenSansRegular";
        UploaderLabel.FontSize = isUploaderArabic ? 17 : 15;
        UploaderLabel.HorizontalTextAlignment = _isWide ? TextAlignment.Start : TextAlignment.Center;
    }

    // Looks at the first letter: U+0600 to U+06FF is the Arabic block of Unicode
    private static bool IsArabic(string? text)
    {
        var first = text?.FirstOrDefault(char.IsLetter) ?? '\0';
        return first is >= '\u0600' and <= '\u06FF';
    }


    // ------- Slider -------

    // The user starts dragging the slider -> stop the slider from following the audio
    private void OnDragStarted(object? sender, EventArgs e)
    {
        _vm?.BeginSeek();
    }

    // The user lets go -> jump to that position.
    // EndSeekAsync handles its own errors, so this async void can't crash the app.
    private async void OnDragCompleted(object? sender, EventArgs e)
    {
        if (_vm is not null)
        {
            await _vm.EndSeekAsync(ProgressSlider.Value);
        }
    }
}
