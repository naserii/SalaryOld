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
    public class MainGroupWebAPIHelper
    {
        private string url = "";
        public HttpClient client = new HttpClient();

        public MainGroupWebAPIHelper()
        {
            this.url = System.Configuration.ConfigurationManager.AppSettings["CommonApiAddress"];
        }

        public List<MainGroupViewModel> Select()
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetList").Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public MainGroupViewModel SelectByID(int ID)
        {
            MainGroupViewModel result = new MainGroupViewModel();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetByID/0?ID=" + ID.ToString()).Result;
            result = JsonConvert.DeserializeObject<MainGroupViewModel>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response Delete(string id, string userId)
        {
            Response result;
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/Delete/" + id + "?userId=" + userId, new StringContent("")).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        #region Level1

        public List<MainGroupViewModel> SelectLevel1()
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetListLevel1").Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response InsertLevel1(MainGroupViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/CreateLevel1/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response UpdateLevel1(MainGroupViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/UpdateLevel1/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        #endregion

        #region Level2

        public List<MainGroupViewModel> SelectLevel2()
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetListLevel2").Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<MainGroupViewModel> SelectByNatureLevel2(int Nature)
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetListByNatureLevel2/0?Nature=" + Nature.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response InsertLevel2(MainGroupViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/CreateLevel2/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response UpdateLevel2(MainGroupViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/UpdateLevel2/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        #endregion

        #region Level3

        public List<MainGroupViewModel> SelectLevel3()
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetListLevel3").Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public List<MainGroupViewModel> SelectByParentIDLevel3(int ParentID)
        {
            List<MainGroupViewModel> result = new List<MainGroupViewModel>();
            HttpResponseMessage response = this.client.GetAsync(this.url + "MainGroup/GetListByParentIDLevel3/0?ParentID=" + ParentID.ToString()).Result;
            result = JsonConvert.DeserializeObject<List<MainGroupViewModel>>(response.Content.ReadAsStringAsync().Result);
            return result;
        }

        public Response InsertLevel3(MainGroupViewModel entity, string userId)
        {
            Response result;

            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/CreateLevel3/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        public Response UpdateLevel3(MainGroupViewModel entity, string userId)
        {
            Response result;
            MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            HttpContent content = new ObjectContent<MainGroupViewModel>(entity, jsonFormatter);
            HttpResponseMessage response = client.PostAsync(this.url + "MainGroup/UpdateLevel3/0?userId=" + userId, content).Result;
            return JsonConvert.DeserializeObject<Response>(response.Content.ReadAsStringAsync().Result);
        }

        #endregion


    }
}
