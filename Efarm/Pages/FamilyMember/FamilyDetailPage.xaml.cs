using Efarm.ViewModels;

namespace Efarm.Pages.FamilyMember;

public partial class FamilyDetailPage : ContentPage
{	
    public FamilyDetailPage(FamilyMemberDetailsViewModel vm)
	{
		InitializeComponent();

        Application.Current.UserAppTheme = AppTheme.Light;    

        BindingContext = vm;
    }
}