// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\
using NoorSound.ViewModels.NavigationBar;


namespace NoorSound.Views.NavigationBar;

public partial class SearchPage : ContentPage
{
	private readonly SearchViewModel _vm;

	public SearchPage(SearchViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm;
	}

	// In Shaa Allah, loads the audios and playlists each time the page appears,
	// - so newly added ones can be found too.
	// LoadData handles its own errors, so this async void can't crash the app.
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.LoadData();
	}
}
