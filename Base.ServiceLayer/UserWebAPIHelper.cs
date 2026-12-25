using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Formatting;
using Base.ServiceLayer.ViewModels;
using Messages;


namespace Base.ServiceLayer
{
    public class UserWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public UserWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<UserViewModel> Select2()
        {
            List<UserViewModel> result = new List<UserViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "User/GetList2").Result;
            result = JsonConvert.DeserializeObject<List<UserViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        

        public UserViewModel SelectByID(int ID)
        {
           UserViewModel result = new UserViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "User/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<UserViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public UserViewModel SelectByNaturalPersonID(int ID)
        {
            UserViewModel result = new UserViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "User/GetByNaturalPersonID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<UserViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public UserViewModel Insert(UserViewModel entity, string userId)
        {
            UserViewModel result = new UserViewModel();
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<UserViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "User/Create/0?userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<UserViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public UserViewModel Update(UserViewModel entity, string userId)
        {
            UserViewModel result = new UserViewModel();
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<UserViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "User/Update/0?userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<UserViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Delete(string id, string userId)
        {
            HttpResponseMessage response = client.PostAsync(this.url + "User/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public UserViewModel Authenticate(string userName, string password)
        {
            UserViewModel result = new UserViewModel();
            HttpResponseMessage response = client.GetAsync(this.url + "User/Authenticate/?userName=" + userName + "&password=" + password).Result;
            result = JsonConvert.DeserializeObject<UserViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
