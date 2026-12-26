using NoorSound.ViewModels.AudioPlay;

namespace NoorSound.Views.AudioPlay;

public partial class AddAudioPage : ContentPage
{
	public AddAudioPage(AddAudioViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await ((AddAudioViewModel)BindingContext).DiscardUnsavedFilesAsync();
    }
}