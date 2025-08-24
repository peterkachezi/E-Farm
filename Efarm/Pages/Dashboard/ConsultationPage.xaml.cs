using Efarm.ViewModels;
using System;

namespace Efarm.Pages.Dashboard;

public partial class ConsultationPage : ContentPage
{
    public ConsultationPage(OurServicesViewModel vm)
    {
        InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;

        BindingContext = vm;    

    }
}