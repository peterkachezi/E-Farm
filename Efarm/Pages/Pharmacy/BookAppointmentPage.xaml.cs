using Efarm.ViewModels;

namespace Efarm.Pages.Pharmacy;

public partial class BookAppointmentPage : ContentPage
{
	public BookAppointmentPage(ConsultationViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}