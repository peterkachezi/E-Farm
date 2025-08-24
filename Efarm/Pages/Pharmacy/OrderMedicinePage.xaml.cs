using Efarm.ViewModels;

namespace Efarm.Pages.Pharmacy;

public partial class OrderMedicinePage : ContentPage
{
    public OrderMedicinePage(OrderViewModel vm) 
    {
        InitializeComponent();

        BindingContext = vm;

        Application.Current.UserAppTheme = AppTheme.Light;
    }


}