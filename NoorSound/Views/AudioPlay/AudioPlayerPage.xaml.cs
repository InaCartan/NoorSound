using NoorSound.ViewModels.AudioPlay;

namespace NoorSound.Views.AudioPlay;

public partial class AudioPlayerPage : ContentPage
{
    public AudioPlayerPage(AudioPlayerViewModel vm)
    {
        InitializeComponent(); 
        BindingContext = vm;
    }
}
