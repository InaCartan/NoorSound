using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using NoorSound.ViewModels.AudioPlay;

namespace NoorSound.Views.AudioPlay;

// Only layout and small animations live here; everything about the audio comes from AudioPlayerViewModel.
public partial class MiniPlayerView : ContentView
{
    // From this width on there is room for the slider and the times
    private const double WideFrom = 720;

    private AudioPlayerViewModel? _vm;

    public MiniPlayerView()
    {
        InitializeComponent();
    }

    // This view is made by the ControlTemplate in App.xaml (not by dependency injection),
    // so it fetches the shared player ViewModel itself, as soon as it belongs to a page.
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        if (Handler?.MauiContext?.Services is { } services && BindingContext is not AudioPlayerViewModel)
        {
            BindingContext = services.GetRequiredService<AudioPlayerViewModel>();
        }
    }


    // ------- Following the player -------

    // Every tab page has its own mini player. It only listens while its page is on screen.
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
        else if (e.PropertyName == nameof(AudioPlayerViewModel.HasAudio) && _vm?.HasAudio == true)
        {
            _ = SlideInAsync();
        }
    }

    // Playing: warm light behind the cover and a bright arch. Paused: the light goes out.
    private void ShowPlayingState(bool animate)
    {
        var isPlaying = _vm?.IsPlaying == true;
        var light = isPlaying ? 1.0 : 0.0;
        var line = isPlaying ? 1.0 : 0.35;

        if (animate)
        {
            // On purpose not awaited: both run at the same time
            _ = Lamp.FadeToAsync(light, 300, Easing.CubicOut);
            _ = ArchLine.FadeToAsync(line, 300, Easing.CubicOut);
        }
        else
        {
            Lamp.Opacity = light;
            ArchLine.Opacity = line;
        }
    }

    // The first audio starts: the bar rises into place
    private async Task SlideInAsync()
    {
        try
        {
            Bar.Opacity = 0;
            Bar.TranslationY = 24;

            await Task.WhenAll(
                Bar.FadeToAsync(1, 250, Easing.CubicOut),
                Bar.TranslateToAsync(0, 0, 250, Easing.CubicOut));
        }
        catch
        {
            // An animation glitch must never hide the mini player
            Bar.Opacity = 1;
            Bar.TranslationY = 0;
        }
    }

    // Small "press" dip, so the user sees the tap registered. The Command opens the player.
    private async void OnOpenTapped(object? sender, TappedEventArgs e)
    {
        try
        {
            await OpenArea.ScaleToAsync(0.97, 70, Easing.CubicOut);
            await OpenArea.ScaleToAsync(1.0, 90, Easing.CubicIn);
        }
        catch
        {
            // An animation glitch must never crash the app
            OpenArea.Scale = 1;
        }
    }


    // ------- Layout -------

    private void OnViewSizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0) return;

        var isWide = Width >= WideFrom;

        // The slider part gets a bit less than half of the bar, the title gets the rest
        var barWidth = Math.Min(Width - Bar.Margin.HorizontalThickness, Bar.MaximumWidthRequest);
        WideControls.WidthRequest = Math.Floor(barWidth * 0.48);
        WideControls.IsVisible = isWide;

        // With a slider next to it, the ring would show the same progress twice
        Ring.ShowProgress = !isWide;
    }


    // ------- Slider (wide screens only, works like the one in the full player) -------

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
