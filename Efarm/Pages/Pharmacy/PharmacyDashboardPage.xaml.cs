using Efarm.ViewModels;

namespace Efarm.Pages.Pharmacy;

public partial class PharmacyDashboardPage : ContentPage
{
    public PharmacyDashboardPage(PharmacyDashboardViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}