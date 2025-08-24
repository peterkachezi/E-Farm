using Efarm.ViewModels;

namespace Efarm.Pages.Callback;

public partial class CallbackDetailPage : ContentPage
{
	public CallbackDetailPage(CallbackDetailsViewModel vm)
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

		BindingContext = vm;
    }
}