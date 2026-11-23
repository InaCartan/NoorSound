using NoorSound.ViewModels.Auth;

namespace NoorSound.Views.Auth;
public partial class SignUpPage : ContentPage
{
	public SignUpPage(LoginViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}