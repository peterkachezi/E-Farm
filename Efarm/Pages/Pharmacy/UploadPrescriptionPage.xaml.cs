using Efarm.ViewModels;

namespace Efarm.Pages.Pharmacy;

public partial class UploadPrescriptionPage : ContentPage
{
	public UploadPrescriptionPage(PharmacyDashboardViewModel vm)
	{
		InitializeComponent();

        BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}