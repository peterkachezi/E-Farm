using Efarm.ViewModels;
using System;

namespace Efarm.Pages.Dashboard;

public partial class DawaPage : ContentPage
{
    public DawaPage(OurServicesViewModel vm)
    {
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;    

    }
}