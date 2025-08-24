using Efarm.BLL.Utils;
using Efarm.DTO.AuthenticationModule;
using Efarm.DTO.FeedbackModule;
using Efarm.DTO.TestimonialModule;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Xamarin.Essentials;

namespace Efarm.BLL.TestimonialModule
{
    public class TestimonialRepository : ITestimonialRepository
    {

        public async Task<Tuple<bool, TestimonialResponse, string>> GetTestimonials()
        {
            try
            {
                var logindetails = Preferences.Get("UserInfo", "0");

                var userDetails = JsonConvert.DeserializeObject<Login>(logindetails);

                var accessToken = userDetails.Access_token;

                var client = new HttpClient();

                client.DefaultRequestHeaders.Accept.Clear();

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response = await client.GetAsync(MaklAPI.ApiUrl + "api/Testimonials/GetTestimonials");

                if (response.IsSuccessStatusCode)
                {
                    string results = response.Content.ReadAsStringAsync().Result;

                    var members = JsonConvert.DeserializeObject<TestimonialResponse>(results);

                    return new Tuple<bool, TestimonialResponse, string>(true, members, "Member details");
                }

                if (response.IsSuccessStatusCode == false)
                {
                    return new Tuple<bool, TestimonialResponse, string>(false, null, "There is no data");
                }

                return new Tuple<bool, TestimonialResponse, string>(false, null, "There is no data");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return new Tuple<bool, TestimonialResponse, string>(false, null, "Member details");
            }
        }
    }
}
