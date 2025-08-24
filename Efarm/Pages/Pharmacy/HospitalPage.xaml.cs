using Efarm.ViewModels;

namespace Efarm.Pages.Pharmacy;

public partial class HospitalPage : ContentPage
{
	public HospitalPage(PharmacyDashboardViewModel vm)
	{
		InitializeComponent();

		BindingContext=vm;	

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}