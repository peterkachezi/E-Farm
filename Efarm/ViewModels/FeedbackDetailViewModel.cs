using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Efarm.BLL.ComplaintModule;
using Efarm.Control;
using Efarm.Utility;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Efarm.DTO.FeedbackModule;
using Efarm.Pages.Feedback;

namespace Efarm.ViewModels
{
    public partial class FeedbackDetailViewModel : BaseViewModel
    {
        [ObservableProperty]
        bool isRefreshing;
        public ObservableCollection<FeedbackDetailDTO> Feedbacks { get; set; } = new();

        private readonly IComplaintRepository complaintRepository;
        public FeedbackDetailViewModel(IComplaintRepository complaintRepository)
        {
            this.complaintRepository = complaintRepository;

            Title = "";
        }



        [RelayCommand]
        public async Task GetHistory()
        {
            if (IsBusy)
            {
                return;
            }
            try
            {
                IsBusy = true;

                if (Feedbacks.Count == 0)
                {
                    var data = (await complaintRepository.GetHistory()).Item2;

                    if (data != null)
                    {
                        var list = data.ListOfFeedbacks.ToList();

                        if (Feedbacks.Count != 0)
                        {
                            Feedbacks.Clear();
                        }
                        foreach (var item in list)
                        {
                            Feedbacks.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                Debug.WriteLine($"Something went wrong:{ex.Message}");

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to fetch data ,please try again later"));

                return;
            }

            finally
            {
                IsBusy = false;

                IsRefreshing = false;
            }

        }


        [RelayCommand]
        public async Task Delete(FeedbackDTO complaintDTO)
        {
            if (IsBusy)
            {
                return;
            }
            try
            {
                //if (connectivity.NetworkAccess != NetworkAccess.Internet)
                //{
                //    await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("No Internet!", "Please check your internet connectivity and try again"));

                //    return;
                //}

                IsBusy = true;

                await TokenValidator.CheckTokenValidity();

                var result = await complaintRepository.DeleteComplaint(complaintDTO);

                if (result == true)
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new SuccessMessage("Success", "Callback request has been successfully deleted"));

                    IsBusy = false;

                    IsRefreshing = true;

                    return;
                }
                if (result == false)
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Request has not been sent please try again"));

                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                Debug.WriteLine($"Something went wrong:{ex.Message}");

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to fetch data ,please try again later"));

                return;
            }

            finally
            {
                IsBusy = false;

                IsRefreshing = false;
            }

        }

        [RelayCommand]
        public async Task CreateFeedBack()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(FeedbackPage), animate: true);

                return;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage.ShowPopupAsync(new ErrorMessage("Warning", "Unable to view details ,please try again"));

                return;
            }
        }
    }
}
