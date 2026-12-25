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
    public class UserLoginsWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public UserLoginsWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public UserLoginsViewModel SelectByID(Guid ID)
        {
            UserLoginsViewModel result = new UserLoginsViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "UserLogins/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<UserLoginsViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public UserLoginsViewModel SelectByInfo(string userId, string moduleId , string IPAddress, string Platform, string BrowserName, string TimeZone, string TimeLocation, string ScreenSize)
        {
            string p = "userId=" +userId+ "&" + "moduleId=" + moduleId + "&" + "IPAddress=" + IPAddress + "&" + "Platform=" + Platform + "&" + "BrowserName=" + BrowserName + "&" + "TimeZone=" + TimeZone + "&" + "TimeLocation=" + TimeLocation + "&" + "ScreenSize=" + ScreenSize;
            UserLoginsViewModel result = new UserLoginsViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "UserLogins/GetByID/0?" + p).Result;
            result = JsonConvert.DeserializeObject<UserLoginsViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public UserLoginsViewModel Insert(UserLoginsViewModel entity, string userId, string moduleId)
        {
            UserLoginsViewModel result = new UserLoginsViewModel();
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<UserLoginsViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "UserLogins/Create/0?moduleId=" + moduleId + "&userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<UserLoginsViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Delete(UserLoginsViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<UserLoginsViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "UserLogins/Delete/0?ID=" + entity.ID.ToString() + "&userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);


        }


    }
}
