using Efarm.ViewModels;

namespace Efarm.Pages.Dashboard;

public partial class OpticalPage : ContentPage
{
    public OpticalPage(OurServicesViewModel vm)
    {
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext=vm;  
    }
}