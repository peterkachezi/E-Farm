using Efarm.ViewModels;

namespace Efarm.Controls;

public partial class FlyoutHeader : ContentView
{
	ProfileViewModel _vm;
    public FlyoutHeader()
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        _vm = new ProfileViewModel();

		BindingContext = _vm;	
	}
}