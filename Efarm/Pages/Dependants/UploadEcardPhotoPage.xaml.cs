using Efarm.ViewModels;

namespace Efarm.Pages.Dependants;

public partial class UploadEcardPhotoPage : ContentPage
{

	FileUploadViewModel _vm;
    public UploadEcardPhotoPage()
	{
		InitializeComponent();

		_vm = new FileUploadViewModel();

		BindingContext = _vm;	

	}
}