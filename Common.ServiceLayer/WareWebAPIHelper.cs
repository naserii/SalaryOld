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
    public class WareWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public WareWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }


        public List<WareViewModel> Select()
        {
            List<WareViewModel> result = new List<WareViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/GetList").Result;
            result = JsonConvert.DeserializeObject<List<WareViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public WareViewModel Select(int ID)
        {
            WareViewModel result = new WareViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/GetByID/" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<WareViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<WareViewModel> SelectTop10()
        {
            List<WareViewModel> result = new List<WareViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/GetListTop10").Result;
            result = JsonConvert.DeserializeObject<List<WareViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public int Count()
        {
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/GetCount").Result;
            return JsonConvert.DeserializeObject<int>(response.Content.ReadAsStringAsync().Result);
        }

        public bool CheckByCodeForInsert(string Code)
        {
            bool result;
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/CheckByCodeForInsert/0?Code=" + Code).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByCodeForUpdate(int ID, string Code)
        {
            bool result;
            string parameters = "Ware/CheckByCodeForUpdate/0?Code=" + Code + "&ID=" + ID.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public WareViewModel Insert(WareViewModel entity, string userId)
        {
            WareViewModel result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Ware/Create/0?userId=" + userId, content).Result;
            result = JsonConvert.DeserializeObject<WareViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }
        public Response Update(WareViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<WareViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "Ware/Update/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }
        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "Ware/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);

        }

        public bool CheckByTechnicalNumForInsert(string TechnicalNum)
        {
            bool result;
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/CheckByTechnicalNumForInsert/0?TechnicalNum=" + TechnicalNum).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByTechnicalNumForUpdate(int ID, string TechnicalNum)
        {
            bool result;
            string parameters = "Ware/CheckByTechnicalNumForUpdate/0?TechnicalNum=" + TechnicalNum + "&ID=" + ID.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByInterNationalCodeForInsert(string InterNationalCode)
        {
            bool result;
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/CheckByInterNationalCodeForInsert/0?InterNationalCode=" + InterNationalCode).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByInterNationalCodeForUpdate(int ID, string InterNationalCode)
        {
            bool result;
            string parameters = "Ware/CheckByInterNationalCodeForUpdate/0?InterNationalCode=" + InterNationalCode + "&ID=" + ID.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByIranCodeForInsert(string IranCode)
        {
            bool result;
            HttpResponseMessage response = this.client.GetAsync(this.url + "Ware/CheckByIranCodeForInsert/0?IranCode=" + IranCode).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public bool CheckByIranCodeForUpdate(int ID, string IranCode)
        {
            bool result;
            string parameters = "Ware/CheckByIranCodeForUpdate/0?IranCode=" + IranCode + "&ID=" + ID.ToString();
            HttpResponseMessage response = this.client.GetAsync(this.url + parameters).Result;
            result = JsonConvert.DeserializeObject<bool>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

    }
}
