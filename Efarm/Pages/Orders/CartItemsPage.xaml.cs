using Efarm.ViewModels;

namespace Efarm.Pages.Orders;

public partial class CartItemsPage : ContentPage
{
	public CartItemsPage(OrderViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }
}