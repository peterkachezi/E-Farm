using Efarm.ViewModels;

namespace Efarm.Pages.HospitalVisit;

public partial class HospitalVisitPage : ContentPage
{
	public HospitalVisitPage(HospitalVisitViewModel vm)
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;	
	}
}