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
using Common.ServiceLayer.ViewModels;
using Messages;

namespace Common.ServiceLayer
{
    public class WareSettingWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WareSettingWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<WareSettingViewModel> Select()
        {
            List<WareSettingViewModel> result = new List<WareSettingViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "WareSetting/GetList").Result;
            result = JsonConvert.DeserializeObject<List<WareSettingViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Update(WareSettingViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareSettingViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "WareSetting/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

    }
}
