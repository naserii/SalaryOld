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
    public class ModuleWebAPIHelper
    {
         private string url = "";
        public HttpClient client = new HttpClient();

        public ModuleWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<ModuleViewModel> Select()
        {
            List<ModuleViewModel> result = new List<ModuleViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Module/GetList").Result;
            result = JsonConvert.DeserializeObject<List<ModuleViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
    }
}
