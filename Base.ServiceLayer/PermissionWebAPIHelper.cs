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
    public class PermissionWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public PermissionWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<PermissionViewModel> Select(int UserID)
        {
            List<PermissionViewModel> result = new List<PermissionViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Permission/GetList/0?UserID=" + UserID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<PermissionViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public PermissionViewModel Select(int UserID, int ObjectID)
        {
            PermissionViewModel result = new PermissionViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Permission/Get/0?UserID=" + UserID.ToString() + "&ObjectID=" + ObjectID.ToString()).Result;
            result = JsonConvert.DeserializeObject<PermissionViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }


        public Response Insert(string IDs, int User_ID, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpResponseMessage response = client.PostAsync(this.url + "Permission/Create/0?userId=" + userId + "&User_ID=" + User_ID.ToString() + "&IDs=" + IDs, null).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);


        }
    }
}
