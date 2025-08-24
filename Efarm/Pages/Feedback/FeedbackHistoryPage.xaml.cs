using Efarm.ViewModels;

namespace Efarm.Pages.Feedback;

public partial class FeedbackHistoryPage : ContentPage
{
	public FeedbackHistoryPage(FeedbackDetailViewModel vm)
	{
		InitializeComponent();

		BindingContext = vm;
	}

    // In your Page's constructor or OnAppearing

}