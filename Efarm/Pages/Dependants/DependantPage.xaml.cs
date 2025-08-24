using Efarm.ViewModels;

namespace Efarm.Pages.Dependants;

public partial class DependantPage : ContentPage
{
	public DependantPage(DependantsViewModel vm)
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;
	}
}