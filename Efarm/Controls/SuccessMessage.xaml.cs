using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;


namespace Efarm.Control;

public partial class SuccessMessage : Popup
{

    public SuccessMessage(string title, string message, string okButtonText = "Ok", string cancelButtonText = "Cancel", bool isInfoPopup = true)
    {
        InitializeComponent();
        lblMessage.Text = message;
        btnCancel.Text = cancelButtonText;
        btnOk.Text = okButtonText;

        if (isInfoPopup)
        {
            btnCancel.IsVisible = false;
        }
        this.Opened += OnPopupOpened;


    }
    private async void OnPopupOpened(object? sender, PopupOpenedEventArgs e)
    {
        // Reset scale in case popup is reopened
        bounceImage.Scale = 1;

        // Bounce animation
        await bounceImage.ScaleTo(1.2, 150, Easing.SinOut);
        await bounceImage.ScaleTo(0.9, 100, Easing.SinOut);
        await bounceImage.ScaleTo(1.1, 80, Easing.SinOut);
        await bounceImage.ScaleTo(0.95, 60, Easing.SinOut);
        await bounceImage.ScaleTo(1.05, 40, Easing.SinOut);
        await bounceImage.ScaleTo(1.0, 20, Easing.SinOut);
    }

    private void btnCancel_Clicked(object sender, EventArgs e)
    {
        Close(false);
    }

    private void btnOk_Clicked(object sender, EventArgs e)
    {
        Close(false);
    }
}