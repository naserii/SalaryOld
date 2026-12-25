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
    public class SecurityObjectsWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public SecurityObjectsWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<SecurityObjectsViewModel> Select()
        {
            List<SecurityObjectsViewModel> result = new List<SecurityObjectsViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "SecurityObjects/GetList").Result;
            result = JsonConvert.DeserializeObject<List<SecurityObjectsViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public SecurityObjectsViewModel Select(string Controller, string Action, string SystemIDs)
        {
            SecurityObjectsViewModel result = new SecurityObjectsViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "SecurityObjects/Get/0?Controller=" + Controller + "&Action=" + Action + "&SystemIDs=" + SystemIDs).Result;
            result = JsonConvert.DeserializeObject<SecurityObjectsViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
