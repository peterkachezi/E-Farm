using Efarm.BLL.MedicalCenterModule;
using Efarm.BLL.MedicineModule;
using Efarm.BLL.OrderModule;
using Efarm.Control;
using Efarm.Controls;
using Efarm.DTO.AuthenticationModule;
using Efarm.DTO.DepartmentModule;
using Efarm.DTO.MedicalCentres;
using Efarm.DTO.MedicineModule;
using Efarm.DTO.OrderModule;
using Efarm.Pages.Orders;
using Efarm.Services;
using Efarm.Utility;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace Efarm.ViewModels
{
    [QueryProperty(nameof(MedicineDTO), nameof(MedicineDTO))]
    public partial class CartViewModel(
        IOrderRepository orderRepository,
        IMedicalCenteRepository medicalCenteRepository,
        IMedicineRepository medicineRepository,
        LocalDbService dbService) : BaseViewModel
    {

        [ObservableProperty]
        string? text;

        public ObservableCollection<OrderDTO>? ListOfOrders { get; set; } = new();

        public ObservableCollection<MedicineDTO>? Medicines { get; set; } = new();
        public ObservableCollection<DosageFormDTO>? DosageForm { get; set; } = new();

        public ObservableCollection<Listofmedicalcentre> ListOfMedicalCentre { get; set; } = new();

        private readonly IOrderRepository orderRepository = orderRepository;

        private readonly IMedicalCenteRepository medicalCenteRepository = medicalCenteRepository;

        private readonly IMedicineRepository medicineRepository = medicineRepository;

        private readonly LocalDbService _dbService = dbService;

        [ObservableProperty]
        bool isRefreshing;

        [ObservableProperty]
        bool _location;

        [ObservableProperty]
        MedicineDTO? medicineDTO;

        [ObservableProperty]
        string? _quantity;


        [ObservableProperty]
        string? _medicineName;

        [ObservableProperty]
        double _quantityValue;


        [ObservableProperty]
        bool _quantityValueHasError;

        [ObservableProperty]
        string? _quantityValueErrorText;


        [ObservableProperty]
        bool _packagingHasError;

        [ObservableProperty]
        string? _packegingErrorText;


        [ObservableProperty]
        string? _medDescription;

        [ObservableProperty]
        int _medicineId;

        [ObservableProperty]
        int _dosageFormId;

        [ObservableProperty]
        string? _dosageFormName;

        private DosageFormDTO? _selectedDosageForm;
        public DosageFormDTO SelectedDosageForm
        {
            get { return _selectedDosageForm; }
            set
            {
                SetProperty(ref _selectedDosageForm, value);

                if (SelectedDosageForm != null)
                {
                    DosageFormId = SelectedDosageForm.id;

                    DosageFormName = SelectedDosageForm.name;
                }
            }
        }


        private MedicineDTO? _selectedMedicine;
        public MedicineDTO SelectedMedicine
        {
            get { return _selectedMedicine; }
            set
            {
                SetProperty(ref _selectedMedicine, value);

                if (SelectedMedicine != null)
                {
                    var k = _selectedMedicine;

                    MedicineName = SelectedMedicine.Name;

                    MedDescription = SelectedMedicine.Description;

                    MedicineId = SelectedMedicine.Id;
                }
            }
        }

        [RelayCommand]
        public async Task CreateOrder()
        {
            try
            {
                if (IsBusy)
                {
                    return;
                }
                var logindetails = Preferences.Get("UserInfo", "0");

                var userDetails = JsonConvert.DeserializeObject<Login>(logindetails);


                if (QuantityValue == 0 || QuantityValue < 1)
                {
                    QuantityValueHasError = true;

                    QuantityValueErrorText = "Please  select  Quantity ";

                    return;
                }
                else
                {
                    QuantityValueHasError = false;

                    QuantityValueErrorText = "";
                }


                if (MedicineId == 0)
                {
                    PackagingHasError = true;

                    PackegingErrorText = "Please  select  package";

                    return;
                }
                else
                {
                    QuantityValueHasError = false;

                    QuantityValueErrorText = "";
                }

                IsBusy = true;

                var order = new OrderDetail()
                {

                    Id = Guid.NewGuid(),

                    OrderDate = DateTime.Now,

                    CreateDate = DateTime.Now,

                    Status = 0,

                    MedicineName = MedicineName,

                    MedicineId = MedicineId,

                    DosageFormId = DosageFormId,

                    Quantity = QuantityValue + " " + DosageFormName,

                };

                await _dbService.Create(order);

                SuccessMessage? popup = new("Success", "Item successfully added to cart"); // This could return null

                if (popup is not null)
                {
                    if (Application.Current?.MainPage != null && popup != null)
                    {
                        await Application.Current.MainPage.ShowPopupAsync(popup);
                    }
                }

                return;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                ErrorMessage? popup = new("Warning", "Unable to process your request ,please try again"); // This could return null

                if (popup is not null)
                {
                    if (Application.Current?.MainPage != null && popup != null)
                    {
                        await Application.Current.MainPage.ShowPopupAsync(popup);
                    }
                }
                return;
            }

            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SubmitOrder()
        {
            try
            {
                if (IsBusy)
                {
                    return;
                }
                IsBusy = true;

                var logindetails = Preferences.Get("UserInfo", "0");

                var userDetails = JsonConvert.DeserializeObject<Login>(logindetails);

                Guid MemberId =Guid.Parse(userDetails.Id);

                var getOrders = await _dbService.GetOrders(MemberId);

                var response = await orderRepository.Create(getOrders);

                if (response == true)
                {
                    var s = "Order has been successfuly submitted";

                    await Shell.Current.GoToAsync($"{nameof(SuccessPage)}?Text={s}", animate: true);

                    return;
                }
                if (response == true)
                {
                    ErrorMessage? popup = new("Warning", "Unable to process your request ,please try again"); // This could return null

                    if (popup is not null)
                    {
                        if (Application.Current?.MainPage != null && popup != null)
                        {
                            await Application.Current.MainPage.ShowPopupAsync(popup);
                        }
                    }
                    return;
                }
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                ErrorMessage? popup = new("Warning", "Unable to process your request ,please try again"); // This could return null

                if (popup is not null)
                {
                    if (Application.Current?.MainPage != null && popup != null)
                    {
                        await Application.Current.MainPage.ShowPopupAsync(popup);
                    }
                }
                return;
            }
            finally
            {
                IsBusy = false;
            }
        }


        [RelayCommand]
        public async Task GetDosageForms()
        {
            try
            {
                var data = await orderRepository.GetDosageForms();

                if (data.Item1 == true)
                {
                    if (data.Item2 != null)
                    {
                        var list = data.Item2.dosageForms;

                        if (DosageForm?.Count() != 0)
                        {
                            DosageForm.Clear();
                        }
                        foreach (var item in list)
                        {
                            DosageForm.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to fetch data ,please try again later"));

                return;
            }

        }


        [RelayCommand]
        public async Task GetListOfMedicines()
        {
            try
            {
                var data = await medicineRepository.GetMedicine();

                if (data.Item1 == true)
                {
                    if (data.Item2 != null)
                    {
                        var list = data.Item2.medicines;

                        if (Medicines?.Count() != 0)
                        {
                            Medicines.Clear();
                        }
                        foreach (var item in list)
                        {
                            Medicines.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to fetch data ,please try again later"));

                return;
            }

        }

        [RelayCommand]
        public async Task GetOrders()
        {

            if (IsBusy)
            {
                return;
            }
            try
            {
                IsBusy = true;

                var getMyOrdeers = (await orderRepository.GetMyOrders()).Item2.orders;

                if (getMyOrdeers != null)
                {

                    if (ListOfOrders?.Count() != 0)
                    {
                        ListOfOrders.Clear();
                    }
                    foreach (var item in getMyOrdeers)
                    {
                        ListOfOrders.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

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
        public async Task ClearCart()
        {

            if (IsBusy)
            {
                return;
            }
            try
            {
                IsBusy = true;

                var response = await orderRepository.DeleteAllOrder();

                if (response == true)
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new SuccessMessage("Success", "Item has been successfully removed from your cart"));

                    if (ListOfOrders?.Count() != 0)
                    {
                        ListOfOrders.Clear();
                    }
                }
                else
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable process your request ,please try again later"));

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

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
        public async Task DeleteOrder(OrderDTO orderDTO)
        {

            if (IsBusy)
            {
                return;
            }
            try
            {
                IsBusy = true;

                var response = await orderRepository.DeleteOrder(orderDTO);

                if (response == true)
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new SuccessMessage("Success", "Item has been successfully removed from your cart"));

                    IsBusy = false;

                    IsRefreshing = true;

                    await GetOrders();
                }
                else
                {
                    await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable process your request ,please try again later"));

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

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
        public async Task GetMedicalCentres()
        {
            if (IsBusy)
            {
                return;
            }
            try
            {
                IsBusy = true;

                var data = (await medicalCenteRepository.GetMedicalcentre());

                if (data.Item1 == false)
                {
                    //await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Info", "There is no visit at the moment,please try again later"));

                    return;
                }
                var list = data.Item2.listOfMedicalCentres.OrderBy(x => x.Location);

                if (ListOfMedicalCentre.Count() != 0)
                {
                    ListOfMedicalCentre.Clear();
                }
                foreach (var item in list)
                {
                    ListOfMedicalCentre.Add(item);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Info", "There is no visit at the moment,please try again later"));

                return;
            }
            finally
            {
                IsBusy = false;

                IsRefreshing = false;
            }

        }

        [RelayCommand]
        public async Task NavigateToCartItems()
        {
            try
            {
                if (IsBusy)
                {
                    return;
                }
                IsBusy = true;

                await Shell.Current.GoToAsync(nameof(CartItemsPage), animate: true);

                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to view details ,please try again"));

                return;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task NavigateToAddToCart()
        {
            try
            {
                if (IsBusy)
                {
                    return;
                }
                IsBusy = true;

                await Shell.Current.GoToAsync(nameof(AddToCartPage), animate: true);

                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                await Application.Current.MainPage?.ShowPopupAsync(new ErrorMessage("Warning", "Unable to view details ,please try again"));

                return;
            }
            finally
            {
                IsBusy = false;
            }
        }



    }


}
