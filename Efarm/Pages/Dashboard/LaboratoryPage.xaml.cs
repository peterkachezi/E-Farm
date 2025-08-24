using Efarm.ViewModels;

namespace Efarm.Pages.Dashboard;

public partial class LaboratoryPage : ContentPage
{
	public LaboratoryPage(OurServicesViewModel vm)
	{
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;
    }
}