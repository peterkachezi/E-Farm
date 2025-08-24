using Efarm.ViewModels;
namespace Efarm.Pages.Dashboard;

public partial class PharmacyPage : ContentPage
{
	public PharmacyPage(OurServicesViewModel vm)
	{
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;
    }
}