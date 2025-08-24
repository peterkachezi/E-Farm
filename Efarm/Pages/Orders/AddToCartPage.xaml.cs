using Efarm.ViewModels;

namespace Efarm.Pages.Orders;

public partial class AddToCartPage : ContentPage
{
	public AddToCartPage(CartViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}