using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Efarm.BLL.AuthenticationModule;
using Efarm.BLL.CallBackModule;
using Efarm.BLL.ComplaintModule;
using Efarm.BLL.ContactusModule;
using Efarm.BLL.CountyModule;
using Efarm.BLL.MemberModule;
using Efarm.Pages.Account;
using Efarm.Pages.Callback;
using Efarm.Pages.ContactUs;
using Efarm.Pages.Dependants;
using Efarm.Pages.HospitalVisit;
using Efarm.ViewModels;
using Efarm.Pages.Dashboard;
using Efarm.BLL.MedicalCenterModule;
using Efarm.BLL.AppointmentModule;
using Efarm.Pages.Appointment;
using Efarm.BLL.FamilyMemberModule;
using Efarm.Pages.FamilyMember;
using Efarm.Pages.MedicalCentres;
using Efarm.Pages.Feedback;
using Efarm.Pages.FindHospital;
using Efarm.BLL.TestimonialModule;
using Efarm.Pages.Settings;
using Efarm.BLL.OfferModule;
using Efarm.Pages.Offers;
using Efarm.BLL.DepartmentModule;
using Syncfusion.Maui.Core.Hosting;
using Efarm.Pages.Pharmacy;
using Efarm.Controls;
using Efarm.BLL.OrderModule;
using Efarm.BLL.MedicineModule;
using Efarm.BLL.ConsultationModule;
using Efarm.Services;
using Efarm.Pages.Orders;
namespace Efarm
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                    .UseMauiCommunityToolkitMediaElement()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("fontawesome-webfont.ttf", "FontAwesome");

                    fonts.AddFont("Poppins-Medium.ttf", "PoppinsMedium");
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                    fonts.AddFont("Poppins-Thin.ttf", "PoppinsThin");
                    fonts.AddFont("Poppins-Light.ttf", "PoppinsLight");

                    fonts.AddFont("Montserrat-Black.ttf", "MontserratBlack");
                    fonts.AddFont("Montserrat-Bold.ttf", "MontserratBold");
                    fonts.AddFont("Montserrat-Italic.ttf", "MontserratItalic");
                    fonts.AddFont("Montserrat-Light.ttf", "MontserratLight");
                    fonts.AddFont("Montserrat-Regular.ttf", "MontserratRegular");
                    fonts.AddFont("Montserrat-Thin.ttf", "MontserratThin");
                    fonts.AddFont("Montserrat-Medium.ttf", "MontserratMedium");
                    fonts.AddFont("Montserrat-SemiBold.ttf", "MontserratSemiBold");

                })

              .UseMauiMaps();


            //Repositories
            builder.Services.AddTransient<IMemberRepository, MemberRepository>();
            builder.Services.AddTransient<IMedicalCenteRepository, MedicalCenteRepository>();
            builder.Services.AddTransient<ICallBackRepository, CallBackRepository>();
            builder.Services.AddTransient<IComplaintRepository, ComplaintRepository>();
            builder.Services.AddTransient<ILoginRepository, LoginRepository>();
            builder.Services.AddTransient<IContactusRepository, ContactusRepository>();
            builder.Services.AddTransient<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddTransient<ICountyRepository, CountyRepository>();
            builder.Services.AddTransient<IFamilyMemberRepository, FamilyMemberRepository>();
            builder.Services.AddTransient<ITestimonialRepository, TestimonialRepository>();
            builder.Services.AddTransient<IOfferRepository, OfferRepository>();
            builder.Services.AddTransient<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddTransient<IOrderRepository, OrderRepository>();
            builder.Services.AddTransient<IMedicineRepository, MedicineRepository>();
            builder.Services.AddTransient<IConsultationRepository, ConsultationRepository>();

            //Pages
  
            builder.Services.AddSingleton<LocalDbService>();
            builder.Services.AddTransient<BookAppointmentPage>();
            builder.Services.AddTransient<VideoPage>();
            builder.Services.AddTransient<SuccessPage>();
            builder.Services.AddTransient<DependantPage>();
            builder.Services.AddTransient<HospitalVisitPage>();
            builder.Services.AddTransient<FeedbackPage>();
            builder.Services.AddTransient<RequestCallbackPage>();
            builder.Services.AddTransient<CallbackDetailPage>();
            builder.Services.AddTransient<ContactUsPage>();
            builder.Services.AddTransient<OfferPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ChangePasswordPage>();
            builder.Services.AddTransient<AppointmentDetailsPage>();
            builder.Services.AddTransient<PharmacyDashboardPage>();
            builder.Services.AddTransient<CartItemsPage>();

            builder.Services.AddTransient<OrderMedicinePage>();
            builder.Services.AddTransient<UploadPrescriptionPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<OtpVerificationPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<AppointmentPage>();
            builder.Services.AddTransient<AddMemberPage>();
            builder.Services.AddTransient<FamilyDetailPage>();
            builder.Services.AddTransient<EditMemberDetailsPage>();
            builder.Services.AddTransient<MedicalCentrePage>();
            builder.Services.AddTransient<FeedbackHistoryPage>();
            builder.Services.AddTransient<MedicalCentreDetailsPage>();
            builder.Services.AddTransient<CountiesPage>();
            builder.Services.AddTransient<ConsultationPage>();
            builder.Services.AddTransient<DawaPage>();
            builder.Services.AddTransient<DentalPage>();
            builder.Services.AddTransient<LaboratoryPage>();
            builder.Services.AddTransient<OpticalPage>();
            builder.Services.AddTransient<PharmacyPage>();
            builder.Services.AddTransient<UltrasoundPage>();
            builder.Services.AddTransient<Radiology>();
            builder.Services.AddTransient<OTPLoginPage>();
            builder.Services.AddTransient<OtpVerificationForgotPassword>();
            builder.Services.AddTransient<SetPINPage>();
            builder.Services.AddTransient<XrayPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<DeleteAccountPage>();
            builder.Services.AddTransient<PharmacyPage>();
            builder.Services.AddTransient<HospitalPage>();
            builder.Services.AddTransient<AddToCartPage>();
            //view models
            builder.Services.AddTransient<ConsultationViewModel>();
            builder.Services.AddTransient<CartViewModel>();
            builder.Services.AddTransient<AlertViewModel>();
            builder.Services.AddTransient<AccountViewModel>();
            builder.Services.AddTransient<DependantsViewModel>();
            builder.Services.AddTransient<HospitalVisitViewModel>();
            builder.Services.AddTransient<FeedbackViewModel>();
            builder.Services.AddTransient<CallbackViewModel>();
            builder.Services.AddTransient<CallbackDetailsViewModel>();
            builder.Services.AddTransient<ContactusViewModel>();
            builder.Services.AddTransient<HomePageViewModel>();
            builder.Services.AddTransient<FeedbackDetailViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<AppointmentViewModel>();
            builder.Services.AddTransient<FamilyMemberViewModel>();
            builder.Services.AddTransient<FamilyMemberDetailsViewModel>();
            builder.Services.AddTransient<EditMemberFamilyViewModel>();
            builder.Services.AddTransient<MedicalCentreLocationViewModel>();
            builder.Services.AddTransient<OurServicesViewModel>();
            builder.Services.AddTransient<CountyViewModel>();
            builder.Services.AddTransient<OnboardingViewModel>();
            builder.Services.AddTransient<OfferViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<ChangePinViewModel>();
            builder.Services.AddTransient<AppointmentDetailsViewModel>();
            builder.Services.AddTransient<PharmacyDashboardViewModel>();
            builder.Services.AddTransient<OrderViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
