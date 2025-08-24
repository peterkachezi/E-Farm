using Efarm.ViewModels;

namespace Efarm.Pages.Account;

public partial class OtpVerificationPageTwo : ContentPage
{
	public OtpVerificationPageTwo(AccountViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;
	}
}