using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Model;
using Salary.Bussiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Salary.MVCUI.AccountingServiceClient;
using Salary.MVCUI.Models;


namespace Salary.MVCUI.Controllers
{
    public class SettlementsAccountingDeductionDealsController : Controller
    {
        // GET: SettlementsAccountingDeductionDeals
        public ActionResult Index(int ID)
        {
            
            SettlementsDeductionDealsBL SettlementsDeductionDealsBL = new SettlementsDeductionDealsBL();
            SettlementsDeductionDeals sdd = SettlementsDeductionDealsBL.Select(ID);

            SettlementsBL SettlementsBL = new SettlementsBL();
            Settlements Settlement = SettlementsBL.Select(sdd.PersonnelID , sdd.Year , sdd.Month);


            AccountingServiceClient.AccountingServiceClient AccountingClient = new AccountingServiceClient.AccountingServiceClient();
            DocumentInsertResponse MaxDocument = AccountingClient.MaxDocumentIDGetInfo();

            LedgerRespone DetailedAccountLevelCount = AccountingClient.GetDetailedAccountLevelCount();

            Models.DocViewModel Doc = new Models.DocViewModel();
            Doc.TafziliLevelCount = DetailedAccountLevelCount.ResponseID;
            Doc.ReferenceNo = Convert.ToString(MaxDocument.result + 1);
            Doc.DocNo = Convert.ToString(MaxDocument.result + 1);

            int jy, jm, jd;
            Hico.Common.DateConvert.GregorianToJalali(DateTime.Now, out jy, out jm, out jd);
            Doc.DocDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            Doc.DocType = "عمومی";
            Doc.IssuedSystem = "حقوق دستمزد";
            Doc.DocStatsus = "موقت";
            Doc.SettlementsDeductionDealID = sdd.ID.ToString();
            var user = UserLoginUtility.GetUser();
            Doc.Issuer = user.NaturalPerson.Name + " " + user.NaturalPerson.Family;

            return View(Doc);
        }

        public ActionResult SettlementsAccountingDeductionDealsDocGetItems([DataSourceRequest] DataSourceRequest dsRequest, int ID, bool aggregation)
        {
            int jy, jm, jd;

            List<Models.DocViewModel> result = new List<Models.DocViewModel>();

            AccountingSettingsBL AccountingSettingsBL = new AccountingSettingsBL();
            AccountingSettings AccountingSettings = AccountingSettingsBL.Select();

            SettlementsDeductionDealsBL SettlementsDeductionDealsBL = new SettlementsDeductionDealsBL();
            SettlementsDeductionDeals sdd = SettlementsDeductionDealsBL.Select(ID);

            DeducationDealBL DeducationDealBL = new DeducationDealBL();
            DeducationDeal dd = DeducationDealBL.Select(sdd.DeducationDealID);

            DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
            DeducationDealType ddt = DeducationDealTypeBL.Select(dd.DeducationDealTypelID);

            AccountingSettingsDeductionDealBL asdd_bl = new AccountingSettingsDeductionDealBL();
            AccountingSettingsDeductionDeal asdd = asdd_bl.Select(ddt.ID);

            SettlementsBL SettlementsBL = new SettlementsBL();
            Settlements Settlement = SettlementsBL.Select(sdd.PersonnelID, sdd.Year, sdd.Month);

            PersonnelOptionBL PersonnelOptionBL = new PersonnelOptionBL();
            PersonnelOption PersonnelOption = PersonnelOptionBL.SelectByPersonnelID(Settlement.PersonnelID);

            StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
            StaffingRulling StaffingRulling = StaffingRullingBL.SelectByPersonnelID(Settlement.PersonnelID);

            AccountingServiceClient.AccountingServiceClient AccountingClient = new AccountingServiceClient.AccountingServiceClient();
            LedgerRespone MoeinInfo = AccountingClient.LedgerGetTotalInfo();

            //گرفتن تفضیلی طرف حساب
            //حساب تفضیلی پرسنل
            DetailedAccountRespone dares_Settlement_Personnel = new DetailedAccountRespone();
            DetailedAccountRequest dareq_Settlement_Personnel = new DetailedAccountRequest() { ID = Settlement.PersonnelID, Type = 0 };
            dares_Settlement_Personnel = AccountingClient.GetDetailedCodeByID(dareq_Settlement_Personnel);

            //حساب تفضیلی مرکز هزینه
            DetailedAccountRespone dares_Settlement_CostCenter = new DetailedAccountRespone();
            DetailedAccountRequest dareq_Settlement_CostCenter = new DetailedAccountRequest() { ID = StaffingRulling.CostCenterID, Type = 0 };
            dares_Settlement_CostCenter = AccountingClient.GetDetailedCodeByID(dareq_Settlement_CostCenter);

            //==========================================================================================================================================================

            #region Settlement

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow = new Models.DocViewModel();

            //معین حساب خالص پرداختنی به پرسنل 
            creditRow.MoeinId = AccountingSettings.PersonnelRights_PayableAccount_moeinID.ToString();
            creditRow.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow.Debit = 0;
            creditRow.Credit = Settlement.Payable;

            //حساب تفضیلی پرسنل
            creditRow.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //creditRow.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //creditRow.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;

            creditRow.MadrakDate = Settlement.CreateDate;
            if (Settlement.ConfirmDate != null)
                creditRow.MadrakDate = (DateTime)Settlement.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow.MadrakDate, out jy, out jm, out jd);
            creditRow.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow.Tafzili3Title = string.Empty;
            creditRow.Tafzili4Title = string.Empty;
            creditRow.Tafzili5Title = string.Empty;
            creditRow.Tafzili6Title = string.Empty;
            creditRow.MoeinDescriptionTitle = string.Empty;
            creditRow.CurrencyTypeTitle = string.Empty;
            creditRow.Count = string.Empty;
            creditRow.Comment = "";

            result.Add(creditRow);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بدهکار
            Models.DocViewModel debitRow = new Models.DocViewModel();

            //معین حساب خالص پرداختنی به پرسنل 
            debitRow.MoeinId = AccountingSettings.PersonnelRights_PayableAccount_moeinID.ToString();
            debitRow.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_AccountTitle;
            debitRow.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_CountStatus;
            debitRow.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            debitRow.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            debitRow.Debit = Settlement.Deduction;
            debitRow.Credit = 0;

            //حساب تفضیلی پرسنل
            debitRow.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            debitRow.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //debitRow.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //debitRow.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;


            debitRow.MadrakDate = Settlement.CreateDate;
            if (Settlement.ConfirmDate != null)
                debitRow.MadrakDate = (DateTime)Settlement.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(debitRow.MadrakDate, out jy, out jm, out jd);
            debitRow.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            debitRow.Tafzili3Title = string.Empty;
            debitRow.Tafzili4Title = string.Empty;
            debitRow.Tafzili5Title = string.Empty;
            debitRow.Tafzili6Title = string.Empty;
            debitRow.MoeinDescriptionTitle = string.Empty;
            debitRow.CurrencyTypeTitle = string.Empty;
            debitRow.Count = string.Empty;
            debitRow.Comment = "بابت تسویه" + "{" + "خالص پرداختی" + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";


            result.Add(debitRow);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================

            #region SettlementPeymentsDeduction

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow_PeymentsDeduction = new Models.DocViewModel();

            //معین حساب هزینه گرد کردن حقوق 
            creditRow_PeymentsDeduction.MoeinId = AccountingSettings.RoundingRights_CostAccount_moeinID.ToString();
            creditRow_PeymentsDeduction.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_PeymentsDeduction.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_PeymentsDeduction.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_PeymentsDeduction.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_PeymentsDeduction.Debit = 0;
            creditRow_PeymentsDeduction.Credit = Settlement.PeymentsDeduction;

            //حساب تفضیلی پرسنل
            creditRow_PeymentsDeduction.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_PeymentsDeduction.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //creditRow_PeymentsDeduction.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //creditRow_PeymentsDeduction.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;

            creditRow_PeymentsDeduction.MadrakDate = Settlement.CreateDate;
            if (Settlement.ConfirmDate != null)
                creditRow_PeymentsDeduction.MadrakDate = (DateTime)Settlement.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_PeymentsDeduction.MadrakDate, out jy, out jm, out jd);
            creditRow_PeymentsDeduction.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_PeymentsDeduction.Tafzili3Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili4Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili5Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili6Title = string.Empty;
            creditRow_PeymentsDeduction.MoeinDescriptionTitle = string.Empty;
            creditRow_PeymentsDeduction.CurrencyTypeTitle = string.Empty;
            creditRow_PeymentsDeduction.Count = string.Empty;
            creditRow_PeymentsDeduction.Comment = "بابت تسویه" + "{" + "کسر پرداخت" + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";

            result.Add(creditRow_PeymentsDeduction);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بدهکار
            Models.DocViewModel debitRow_PeymentsDeduction = new Models.DocViewModel();

            //معین حساب هزینه گرد کردن حقوق 
            debitRow_PeymentsDeduction.MoeinId = AccountingSettings.RoundingRights_CostAccount_moeinID.ToString();
            debitRow_PeymentsDeduction.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_AccountTitle;
            debitRow_PeymentsDeduction.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_CountStatus;
            debitRow_PeymentsDeduction.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            debitRow_PeymentsDeduction.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_PeymentsDeduction.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            debitRow_PeymentsDeduction.Debit = Settlement.PeymentsPayable;
            debitRow_PeymentsDeduction.Credit = 0;

            //حساب تفضیلی پرسنل
            debitRow_PeymentsDeduction.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            debitRow_PeymentsDeduction.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //debitRow_PeymentsDeduction.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //debitRow_PeymentsDeduction.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;


            debitRow_PeymentsDeduction.MadrakDate = Settlement.CreateDate;
            if (Settlement.ConfirmDate != null)
                debitRow_PeymentsDeduction.MadrakDate = (DateTime)Settlement.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(debitRow_PeymentsDeduction.MadrakDate, out jy, out jm, out jd);
            debitRow_PeymentsDeduction.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            debitRow_PeymentsDeduction.Tafzili3Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili4Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili5Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili6Title = string.Empty;
            debitRow_PeymentsDeduction.MoeinDescriptionTitle = string.Empty;
            debitRow_PeymentsDeduction.CurrencyTypeTitle = string.Empty;
            debitRow_PeymentsDeduction.Count = string.Empty;
            debitRow_PeymentsDeduction.Comment = "بابت تسویه" + "{" + "اضافه پرداخت" + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";


            result.Add(debitRow_PeymentsDeduction);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================



            #region SettlementsDeductionDeals

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار

            Models.DocViewModel creditRow_SettlementsDeductionDeals = new Models.DocViewModel();

            //معین حساب هزینه گرد کردن حقوق 
            creditRow_SettlementsDeductionDeals.MoeinId = asdd.moeinID.ToString();
            creditRow_SettlementsDeductionDeals.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_SettlementsDeductionDeals.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_SettlementsDeductionDeals.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_SettlementsDeductionDeals.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            if (sdd.MustTakeFromPersonnel == true) //مزایا
            {
                creditRow_SettlementsDeductionDeals.Debit = 0;
                creditRow_SettlementsDeductionDeals.Credit = sdd.PaidTotalPrice;
            }
            else //کسر
            {
                creditRow_SettlementsDeductionDeals.Debit = sdd.PaidTotalPrice;
                creditRow_SettlementsDeductionDeals.Credit = 0;
            }          

            //حساب تفضیلی پرسنل
            creditRow_SettlementsDeductionDeals.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_SettlementsDeductionDeals.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //creditRow_SettlementsDeductionDeals.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //creditRow_SettlementsDeductionDeals.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;

            creditRow_SettlementsDeductionDeals.MadrakDate = sdd.CreateDate;

            Hico.Common.DateConvert.GregorianToJalali(creditRow_SettlementsDeductionDeals.MadrakDate, out jy, out jm, out jd);
            creditRow_SettlementsDeductionDeals.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_SettlementsDeductionDeals.Tafzili3Title = string.Empty;
            creditRow_SettlementsDeductionDeals.Tafzili4Title = string.Empty;
            creditRow_SettlementsDeductionDeals.Tafzili5Title = string.Empty;
            creditRow_SettlementsDeductionDeals.Tafzili6Title = string.Empty;
            creditRow_SettlementsDeductionDeals.MoeinDescriptionTitle = string.Empty;
            creditRow_SettlementsDeductionDeals.CurrencyTypeTitle = string.Empty;
            creditRow_SettlementsDeductionDeals.Count = string.Empty;
            creditRow_SettlementsDeductionDeals.Comment = "بابت تسویه" + "{" + ddt.Title + "}";

            result.Add(creditRow_SettlementsDeductionDeals);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بدهکار
            Models.DocViewModel debitRow_SettlementsDeductionDeals = new Models.DocViewModel();

            //معین حساب هزینه گرد کردن حقوق 
            debitRow_SettlementsDeductionDeals.MoeinId = AccountingSettings.RoundingRights_CostAccount_moeinID.ToString();
            debitRow_SettlementsDeductionDeals.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_AccountTitle;
            debitRow_SettlementsDeductionDeals.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_CountStatus;
            debitRow_SettlementsDeductionDeals.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            debitRow_SettlementsDeductionDeals.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(debitRow_SettlementsDeductionDeals.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            if (sdd.MustTakeFromPersonnel == false) //مزایا
            {
                debitRow_SettlementsDeductionDeals.Debit = 0;
                debitRow_SettlementsDeductionDeals.Credit = sdd.PaidTotalPrice;
            }
            else //کسر
            {
                debitRow_SettlementsDeductionDeals.Debit = sdd.PaidTotalPrice;
                debitRow_SettlementsDeductionDeals.Credit = 0;
            }

            //حساب تفضیلی پرسنل
            debitRow_SettlementsDeductionDeals.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            debitRow_SettlementsDeductionDeals.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            //debitRow_SettlementsDeductionDeals.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
            //debitRow_SettlementsDeductionDeals.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;

            debitRow_SettlementsDeductionDeals.MadrakDate = sdd.CreateDate;

            Hico.Common.DateConvert.GregorianToJalali(debitRow_SettlementsDeductionDeals.MadrakDate, out jy, out jm, out jd);
            debitRow_SettlementsDeductionDeals.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            debitRow_SettlementsDeductionDeals.Tafzili3Title = string.Empty;
            debitRow_SettlementsDeductionDeals.Tafzili4Title = string.Empty;
            debitRow_SettlementsDeductionDeals.Tafzili5Title = string.Empty;
            debitRow_SettlementsDeductionDeals.Tafzili6Title = string.Empty;
            debitRow_SettlementsDeductionDeals.MoeinDescriptionTitle = string.Empty;
            debitRow_SettlementsDeductionDeals.CurrencyTypeTitle = string.Empty;
            debitRow_SettlementsDeductionDeals.Count = string.Empty;
            debitRow_SettlementsDeductionDeals.Comment = "بابت تسویه" + "{" + ddt.Title + "}";


            result.Add(debitRow_SettlementsDeductionDeals);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================

            #region تجمیع سند

            if (aggregation)
            {
                result = (from x in result
                          group x by new { x.MoeinId, x.Tafzili1Id, x.Tafzili2Id, x.Tafzili3Id, x.Tafzili4Id, x.Tafzili5Id, x.Tafzili6Id, x.MadrakDateStr } into grp
                          select new DocViewModel
                          {
                              MoeinId = grp.Max(x => x.MoeinId),
                              MoeinTitle = grp.Max(x => x.MoeinTitle),
                              MoeinDescriptionTitle = grp.Max(x => x.MoeinDescriptionTitle),

                              Tafzili1Id = grp.Max(x => x.Tafzili1Id),
                              Tafzili1Title = grp.Max(x => x.Tafzili1Title),

                              Tafzili2Id = grp.Max(x => x.Tafzili2Id),
                              Tafzili2Title = grp.Max(x => x.Tafzili2Title),

                              Tafzili3Title = grp.Max(x => x.Tafzili3Title),
                              Tafzili4Title = grp.Max(x => x.Tafzili4Title),
                              Tafzili5Title = grp.Max(x => x.Tafzili5Title),
                              Tafzili6Title = grp.Max(x => x.Tafzili6Title),

                              Debit = grp.Sum(x => x.Debit),
                              Credit = grp.Sum(x => x.Credit),

                              IsTedadi = grp.Max(x => x.IsTedadi),
                              IsCurrency = grp.Max(x => x.IsCurrency),
                              IsRelationByMadrakNo = grp.Max(x => x.IsRelationByMadrakNo),

                              MadrakDateStr = grp.Max(x => x.MadrakDateStr),

                              CurrencyTypeTitle = grp.Max(x => x.CurrencyTypeTitle),
                              Count = grp.Max(x => x.Count)

                          }).ToList();
            }

            #endregion

            //==========================================================================================================================================================

            return Json(result.ToDataSourceResult(dsRequest));

            //==========================================================================================================================================================

        }

    }
}