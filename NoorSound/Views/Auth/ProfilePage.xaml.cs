// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\
using NoorSound.ViewModels.Auth;
namespace NoorSound.Views.Auth;

public partial class ProfilePage : ContentPage
{
	private readonly ProfileViewModel _vm;

	public ProfilePage(ProfileViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm; 
	}

    // In Shaa Allah, this func is called when this page appears, and calls the GetAudio func to get the audios,
    // - thus refreshing the page
    // In Shaa Allah, the func is automatically called.
    protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.LoadProfile();
	}
}