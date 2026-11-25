using NoorSound.ViewModels.Auth;

namespace NoorSound.Views.Auth;
public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}