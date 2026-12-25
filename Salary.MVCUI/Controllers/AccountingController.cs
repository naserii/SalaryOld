using Base.ServiceLayer;
using Messages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Salary.Bussiness;
using Salary.Model;
using Salary.MVCUI.AccountingServiceClient;
using Salary.MVCUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class AccountingController : Controller
    {
        // GET: Accounting
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult LedgerDefinationGetInfos(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            LedgerRequest request = new LedgerRequest
            {
                RequestID = moeinID
            };
            response = client.LedgerDefinationGetInfos(request);
            return Json(response.DefinationList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult LedgerGetTotalInfo()
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            response = client.LedgerGetTotalInfo();
            return Json(response.ledgerInfoList, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// گرفتن اطلاعات معین با شناسه معین
        /// </summary>
        /// <param name="moeinId"></param>
        /// <returns></returns>
        public ActionResult LedgerGetInfoById(int moeinId)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            LedgerRequest request = new LedgerRequest()
            {

                LedgerID = moeinId
            };
            response = client.LedgerGetInfoById(request);
            return Json(response.ledgerInfo, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// گرفتن تفضیلی های طرف حساب
        /// </summary>
        /// <param name="moeinId"></param>
        /// <returns></returns>
        public ActionResult AccountingPartyGet(int customerId)
        {
            try
            {

                NaturalPersonWebAPIHelper helper = new NaturalPersonWebAPIHelper();
                Base.ServiceLayer.ViewModels.NaturalPersonViewModel person = helper.SelectByID(customerId.ToString());
                LegalNaturalTypeWebAPIHelper helper2 = new LegalNaturalTypeWebAPIHelper();
                Base.ServiceLayer.ViewModels.LegalNaturalTypeViewModel lnt = helper2.SelectByNaturalPersonID(customerId.ToString());
                customerId = lnt.ID;

                List<DetailedAccountDTO> list = new List<DetailedAccountDTO>();
                Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
                DetailedAccountRespone response = new DetailedAccountRespone();
                DetailedAccountRequest request = new DetailedAccountRequest() { ID = customerId, Type = 0 };
                response = client.GetDetailedCodeByID(request);//گرفتن تفضیلی طرف حساب

                if (response.DetailedAccountList != null && response.DetailedAccountList.Count() > 0)
                    list = response.DetailedAccountList.ToList();


                if (list != null)
                    return Content(list[0].DetailedCode);
                else
                    return Content("-1");
            }
            catch (Exception)
            {
                return Content("-1");
            }

        }


        public JsonResult LedgerLevelsGetInfos(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            if (ds != null && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                result.Concat(ds.Tables[1].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());

            if (ds != null && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                result.Concat(ds.Tables[2].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());

            if (ds != null && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
                result.Concat(ds.Tables[3].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());

            if (ds != null && ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
                result.Concat(ds.Tables[4].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());

            if (ds != null && ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0)
                result.Concat(ds.Tables[5].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());


            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel1(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                result = ds.Tables[0].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel2(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                result = ds.Tables[1].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel3(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                result = ds.Tables[2].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel4(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
                result = ds.Tables[3].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel5(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
                result = ds.Tables[4].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTafziliLevel6(int moeinID)
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();
            List<LedgerViewModel> result = new List<LedgerViewModel>();
            DataSet ds = new DataSet();
            LedgerRequest request = new LedgerRequest
            {
                LedgerID = moeinID
            };
            response = client.LedgerLevelsGetInfos(request);
            ds = JsonConvert.DeserializeObject<DataSet>(response.levelsDS);
            if (ds != null && ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0)
                result = ds.Tables[5].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public string MaxDocumentIDGetInfo()
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            DocumentInsertResponse response = new DocumentInsertResponse();

            response = client.MaxDocumentIDGetInfo();
            return response.result.ToString();
        }
        public string GetDetailedAccountLevelCount()
        {
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            LedgerRespone response = new LedgerRespone();

            response = client.GetDetailedAccountLevelCount();
            return response.ResponseID.ToString();
        }
        public ActionResult GetDetailedCodeByID()
        {
            string TafziliCustomerAll = string.Empty;
            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            DetailedAccountRespone response5 = new DetailedAccountRespone();
            DetailedAccountRequest request5 = new DetailedAccountRequest()
            {
                ID = 0,
                Type = 0
            };
            response5 = client.GetDetailedCodeByID(request5);
            return Json(response5.DetailedAccountList, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public ActionResult InsertDoc(string sanadDate, string sanadNo, string subNo, string comment, string sanadItems, int currencyRate, string entitySelectedId, int entityType, int sanadType)
        {
            Response res = new Response();
            string message = string.Empty;

            AccountingServiceClient.AccountingServiceClient client = new AccountingServiceClient.AccountingServiceClient();

            SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
            SettlementsBL SettlementsBL = new SettlementsBL();
            SettlementsDeductionDealsBL SettlementsDeductionDealsBL = new SettlementsDeductionDealsBL();

            if (!string.IsNullOrEmpty(sanadItems))
            {
                JArray items = null;
                if (!string.IsNullOrEmpty(sanadItems))
                {
                    items = JArray.Parse(sanadItems);
                }
                for (int i = 0; i < items.Count; i++)
                {
                    int MoeinId = 0;
                    string tafzili1 = "";
                    string tafzili2 = "";
                    string tafzili3 = "";
                    string tafzili4 = "";
                    string tafzili5 = "";
                    string tafzili6 = "";
                    MoeinId = ((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinId"])).Value != null ? Convert.ToInt32(((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinId"])).Value.ToString()) : 0;
                    tafzili1 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili1Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili1Id"])).Value.ToString()) : string.Empty;
                    tafzili2 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili2Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili2Id"])).Value.ToString()) : string.Empty;
                    tafzili3 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili3Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili3Id"])).Value.ToString()) : string.Empty;
                    tafzili4 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili4Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili4Id"])).Value.ToString()) : string.Empty;
                    tafzili5 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili5Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili5Id"])).Value.ToString()) : string.Empty;
                    tafzili6 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili6Id"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili6Id"])).Value.ToString()) : string.Empty;

                    LedgerRespone Ledgerresponse = new LedgerRespone();
                    List<LedgerViewModel> result1 = new List<LedgerViewModel>();
                    List<LedgerViewModel> result2 = new List<LedgerViewModel>();
                    List<LedgerViewModel> result3 = new List<LedgerViewModel>();
                    List<LedgerViewModel> result4 = new List<LedgerViewModel>();
                    List<LedgerViewModel> result5 = new List<LedgerViewModel>();
                    List<LedgerViewModel> result6 = new List<LedgerViewModel>();
                    DataSet ds = new DataSet();
                    List<string> tafziliCodeList = new List<string>();
                    LedgerRequest Ledgerrequest = new LedgerRequest
                    {
                        LedgerID = MoeinId
                    };
                    Ledgerresponse = client.LedgerLevelsGetInfos(Ledgerrequest);
                    ds = JsonConvert.DeserializeObject<DataSet>(Ledgerresponse.levelsDS);
                    if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                    {
                        result1 = ds.Tables[0].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList();
                        if (string.IsNullOrEmpty(tafzili1))
                            message += "معین دارای  سطح 1 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result1.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili1) && !tafziliCodeList.Contains(tafzili1))
                            message += "تفضیلی 1 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }
                    if (ds != null && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                    {
                        result2 = (ds.Tables[1].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());
                        if (string.IsNullOrEmpty(tafzili2))
                            message += "معین دارای  سطح 2 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result2.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili2) && !tafziliCodeList.Contains(tafzili2))
                            message += "تفضیلی 2 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }
                    if (ds != null && ds.Tables[2] != null && ds.Tables[2].Rows.Count > 0)
                    {
                        result3 = (ds.Tables[2].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());
                        if (string.IsNullOrEmpty(tafzili3))
                            message += "معین دارای  سطح 3 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result3.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili3) && !tafziliCodeList.Contains(tafzili3))
                            message += "تفضیلی 3 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }

                    if (ds != null && ds.Tables[3] != null && ds.Tables[3].Rows.Count > 0)
                    {
                        result4 = (ds.Tables[3].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());
                        if (string.IsNullOrEmpty(tafzili4))
                            message += "معین دارای  سطح 4 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result4.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili4) && !tafziliCodeList.Contains(tafzili4))
                            message += "تفضیلی 4 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }

                    if (ds != null && ds.Tables[4] != null && ds.Tables[4].Rows.Count > 0)
                    {
                        result5 = (ds.Tables[4].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());
                        if (string.IsNullOrEmpty(tafzili5))
                            message += "معین دارای  سطح 5 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result5.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili5) && !tafziliCodeList.Contains(tafzili5))
                            message += "تفضیلی 5 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }

                    if (ds != null && ds.Tables[5] != null && ds.Tables[5].Rows.Count > 0)
                    {
                        result6 = (ds.Tables[5].AsEnumerable().Select(dataRow => new LedgerViewModel { Name = dataRow.Field<string>("Name"), Code = dataRow.Field<string>("Code") }).ToList());
                        if (string.IsNullOrEmpty(tafzili6))
                            message += "معین دارای  سطح 6 تفضیلی می باشد که انتخاب نشده است" + "</br>";
                        tafziliCodeList = result6.Select(x => x.Code).ToList();
                        if (!string.IsNullOrEmpty(tafzili6) && !tafziliCodeList.Contains(tafzili6))
                            message += "تفضیلی 6 انتخاب شده تفضیلی معین مورد نظر نمی باشد" + "</br>";
                    }
                }
            }
            if (!String.IsNullOrEmpty(message))
            {
                res.Message = message;
                res.MessageType = MessageType.Error;//error
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            else
            {
                OperatorDTO operating = new OperatorDTO();
                operating.ID = Convert.ToInt64(Request.Cookies["CurrentCustomerId"].Value);//response1.UserDto.NaturalPersonID;
                ModuleWebAPIHelper moduleHelper = new ModuleWebAPIHelper();
                var module = moduleHelper.Select();
                AccountingDocumentInsertDTO accountingDocumentInsertDTO = new AccountingDocumentInsertDTO
                {
                    DocumentDate = Hico.Common.DateConvert.JalaliToGregorian(sanadDate),
                    DocumentNumber = sanadNo,
                    SubsidiaryNumber = subNo,
                    DocumentType = 0,
                    DocumentStatus = 0,
                    IssuedFromSystem = 2,
                    ExportingID = operating,
                    Description = comment,
                };

                List<AccountingDocumentLedgersInsertDTO> AccountingDocumentLedgersInsertInfoList = new List<AccountingDocumentLedgersInsertDTO>();

                if (!string.IsNullOrEmpty(sanadItems))
                {
                    JArray items = null;
                    if (!string.IsNullOrEmpty(sanadItems))
                    {
                        items = JArray.Parse(sanadItems);
                    }
                    for (int i = 0; i < items.Count; i++)
                    {
                        AccountingDocumentLedgersInsertDTO dto = new AccountingDocumentLedgersInsertDTO()
                        {
                            LedgerInfo = new LedgerDTO
                            {
                                L_ID = ((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinId"])).Value != null ? Convert.ToInt32(((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinId"])).Value.ToString()) : 0,
                            },
                            DescriptionID = ((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinDescriptionId"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinDescriptionId"])).Value.ToString() != string.Empty ? Convert.ToInt32(((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinDescriptionId"])).Value.ToString()) : 0,
                            DebtorAmount = ((Newtonsoft.Json.Linq.JValue)(items[i]["Debit"])).Value != null ? Convert.ToInt64(((Newtonsoft.Json.Linq.JValue)(items[i]["Debit"])).Value.ToString().Split('.')[0]) : 0,
                            CreditorAmount = ((Newtonsoft.Json.Linq.JValue)(items[i]["Credit"])).Value != null ? Convert.ToInt64(((Newtonsoft.Json.Linq.JValue)(items[i]["Credit"])).Value.ToString().Split('.')[0]) : 0,
                            DocumentNumber = ((Newtonsoft.Json.Linq.JValue)(items[i]["MadrakNo"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["MadrakDate"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["MadrakNo"])).Value.ToString()) : string.Empty,
                            DocumentDate = ((Newtonsoft.Json.Linq.JValue)(items[i]["MadrakDate"])).Value != null ? Hico.Common.DateConvert.JalaliToGregorian(((Newtonsoft.Json.Linq.JValue)(items[i]["MadrakDate"])).Value.ToString()) : DateTime.Now,
                            DetailedCodeLevel1 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili1Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili1Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili1Id"])).Value.ToString()) : string.Empty,
                            DetailedCodeLevel2 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili2Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili2Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili2Id"])).Value.ToString()) : string.Empty,
                            DetailedCodeLevel3 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili3Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili3Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili3Id"])).Value.ToString()) : string.Empty,
                            DetailedCodeLevel4 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili4Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili4Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili4Id"])).Value.ToString()) : string.Empty,
                            DetailedCodeLevel5 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili5Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili5Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili5Id"])).Value.ToString()) : string.Empty,
                            DetailedCodeLevel6 = ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili6Id"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili6Id"])).Value.ToString() != string.Empty ? (((Newtonsoft.Json.Linq.JValue)(items[i]["Tafzili6Id"])).Value.ToString()) : string.Empty,
                            CurrencyTypeID = new OverallInsertDTO
                            {
                                ID = ((Newtonsoft.Json.Linq.JValue)(items[i]["CurrencyTypeId"])).Value != null ? !string.IsNullOrEmpty(((Newtonsoft.Json.Linq.JValue)(items[i]["CurrencyTypeId"])).Value.ToString().Trim()) ? Convert.ToInt32(((Newtonsoft.Json.Linq.JValue)(items[i]["CurrencyTypeId"])).Value.ToString()) : 0 : 0,

                            },
                            //CurrencyRate = currencyRate,
                            Count = ((Newtonsoft.Json.Linq.JValue)(items[i]["Count"])).Value != null && ((Newtonsoft.Json.Linq.JValue)(items[i]["Count"])).Value.ToString() != string.Empty ? Convert.ToInt32(((Newtonsoft.Json.Linq.JValue)(items[i]["Count"])).Value.ToString()) : 0,
                            Description = ((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinDescription"])).Value != null ? (((Newtonsoft.Json.Linq.JValue)(items[i]["MoeinDescription"])).Value.ToString()) : string.Empty,
                        };

                        AccountingDocumentLedgersInsertInfoList.Add(dto);
                    }
                }

                accountingDocumentInsertDTO.AccountingDocumentLedgersInsertInfoList = AccountingDocumentLedgersInsertInfoList.ToArray();
                DocumentInsertResponse response = new DocumentInsertResponse();

                DocumentInsertRequest request = new DocumentInsertRequest
                {
                    tempAccountingDocumentInsertInfo = accountingDocumentInsertDTO,
                    SrcEntity = entityType,
                    SrcEntityID = entitySelectedId,
                    SrcModule = module.Where(x => x.Name == "Salary").FirstOrDefault().ID.ToString()
                };

                response = client.AccountingDocumentInsertSetInfo(request);

                if (response.result > 0)
                {
                    List<int> entityIds = entitySelectedId.Split(',').Select(int.Parse).ToList();

                    List<AccountingDocInfo> accDocList = new List<AccountingDocInfo>();
                    AccountingDocInfoBL accBl = new AccountingDocInfoBL();

                    foreach (var i in entityIds)
                    {
                        AccountingDocInfo accDoc = new AccountingDocInfo()
                        {
                            CreateDate = DateTime.Now,
                            DocId = response.result,
                            DocType = sanadType,
                            SourceEntityId = i,
                            SourceEntityType = entityType,
                            UserId = UserLoginUtility.GetUserID(),
                        };

                        accDocList.Add(accDoc);

                        if (entityType == (int)StaticData.EntityType.SalaryCalculation)
                        {
                            SalaryCalculationsBL.Update_AccountingDocStatus(Convert.ToInt32(entitySelectedId), UserLoginUtility.GetUserID());
                        }
                        else if (entityType == (int)StaticData.EntityType.Settlements)
                        {
                            SettlementsBL.Update_AccountingDocStatus(Convert.ToInt32(entitySelectedId), UserLoginUtility.GetUserID());
                        }
                        else if (entityType == (int)StaticData.EntityType.SettlementsAccountingDeductionDeals)
                        {
                            SettlementsDeductionDealsBL.Update_AccountingDocStatus(Convert.ToInt32(entitySelectedId), UserLoginUtility.GetUserID());
                        }
                    }

                    accBl.Insert(accDocList, UserLoginUtility.GetUserIDString());

                }

                res.Message = "ثبت سند با موفقیت انجام شد";
                res.MessageType = 0;

                return Json(res, JsonRequestBehavior.AllowGet);
            }
        }
    }
}