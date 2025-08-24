using Efarm.ViewModels;

namespace Efarm.Pages.ContactUs;

public partial class ContactUsPage : ContentPage
{
	public ContactUsPage(ContactusViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;


        Application.Current.UserAppTheme = AppTheme.Light;

    }
}