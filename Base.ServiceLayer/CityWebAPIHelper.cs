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
    public class CityWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public CityWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["BaseApiAddress"];
        }

        public List<CityViewModel> Select()
        {
            List<CityViewModel> result = new List<CityViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "City/GetList").Result;
            result = JsonConvert.DeserializeObject<List<CityViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<CityViewModel> SelectByProvinceID(int ProvinceID)
        {
            List<CityViewModel> result = new List<CityViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "City/GetListByProvinceFilter/0?provinceId=" + ProvinceID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<CityViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Insert(CityViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CityViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "City/Create/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Update(CityViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<CityViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "City/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "City/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }
    }
}
