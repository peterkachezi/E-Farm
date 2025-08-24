using Efarm.ViewModels;

namespace Efarm.Pages.Dashboard;

public partial class DashboardPage : ContentPage
{
    private HomePageViewModel _vm;
    public DashboardPage()
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        _vm= new HomePageViewModel();

        BindingContext = _vm;

        Application.Current.UserAppTheme = AppTheme.Light;
       
    }



}