using Efarm.ViewModels;

namespace Efarm.Pages.Dashboard;

public partial class UltrasoundPage : ContentPage
{
    public UltrasoundPage(OurServicesViewModel vm)
    {
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;
    }
}