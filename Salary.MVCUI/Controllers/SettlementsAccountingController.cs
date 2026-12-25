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
    public class SettlementsAccountingController : Controller
    {
        // GET: SettlementsAccounting
        public ActionResult Index(int ID)
        {
            SettlementsBL SettlementsBL = new SettlementsBL();
            Settlements Settlement = SettlementsBL.Select(ID);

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
            Doc.SettlementID = ID.ToString();
            var user = UserLoginUtility.GetUser();
            Doc.Issuer = user.NaturalPerson.Name + " " + user.NaturalPerson.Family;

            return View(Doc);
        }

        public ActionResult SettlementsDocGetItems([DataSourceRequest] DataSourceRequest dsRequest, int ID, bool aggregation)
        {
            int jy, jm, jd;

            List<Models.DocViewModel> result = new List<Models.DocViewModel>();

            AccountingSettingsBL AccountingSettingsBL = new AccountingSettingsBL();
            AccountingSettings AccountingSettings = AccountingSettingsBL.Select();

            SettlementsBL SettlementsBL = new SettlementsBL();
            Settlements Settlement = SettlementsBL.Select(ID);

            SettlementsLegalFactorsBL SettlementsLegalFactorsBL = new SettlementsLegalFactorsBL();
            List<SettlementsLegalFactors> lst_SettlementsLegalFactors = SettlementsLegalFactorsBL.Select(Settlement.PersonnelID, Settlement.Year, Settlement.Month);

            SettlementsLeavesBL SettlementsLeavesBL = new SettlementsLeavesBL();
            List<SettlementsLeaves> lst_SettlementsLeaves = SettlementsLeavesBL.Select(Settlement.PersonnelID, Settlement.Year, Settlement.Month);

            //SettlementsDeductionDealsBL SettlementsDeductionDealsBL = new SettlementsDeductionDealsBL();
            //List<SettlementsDeductionDeals> lst_SettlementsDeductionDeals = SettlementsDeductionDealsBL.Select(Settlement.PersonnelID, Settlement.Year, Settlement.Month);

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
            try
            {
                creditRow.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow.Tafzili2Id = "";
                creditRow.Tafzili2Title = "";
            }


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
            try
            {
                debitRow.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                debitRow.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                debitRow.Tafzili2Id = "";
                debitRow.Tafzili2Title = "";
            }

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
            try
            {
                creditRow_PeymentsDeduction.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow_PeymentsDeduction.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow_PeymentsDeduction.Tafzili2Id = "";
                creditRow_PeymentsDeduction.Tafzili2Title = "";
            }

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
            try
            {
                debitRow_PeymentsDeduction.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                debitRow_PeymentsDeduction.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                debitRow_PeymentsDeduction.Tafzili2Id = "";
                debitRow_PeymentsDeduction.Tafzili2Title = "";
            }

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

            #region SettlementTax

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow_Tax = new Models.DocViewModel();

            //حساب پرداخت مالیات بر دستمزد 
            creditRow_Tax.MoeinId = AccountingSettings.TaxOnWages_PayableAccount_moeinID.ToString();
            creditRow_Tax.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Tax.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Tax.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Tax.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Tax.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Tax.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Tax.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Tax.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Tax.Debit = 0;
            creditRow_Tax.Credit = Settlement.TaxPrice;

            //حساب تفضیلی پرسنل
            creditRow_Tax.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Tax.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

            creditRow_Tax.Tafzili2Id = "";
            creditRow_Tax.Tafzili2Title = "";

            creditRow_Tax.MadrakDate = Settlement.CreateDate;
            if (Settlement.ConfirmDate != null)
                creditRow_Tax.MadrakDate = (DateTime)Settlement.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Tax.MadrakDate, out jy, out jm, out jd);
            creditRow_Tax.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Tax.Tafzili3Title = string.Empty;
            creditRow_Tax.Tafzili4Title = string.Empty;
            creditRow_Tax.Tafzili5Title = string.Empty;
            creditRow_Tax.Tafzili6Title = string.Empty;
            creditRow_Tax.MoeinDescriptionTitle = string.Empty;
            creditRow_Tax.CurrencyTypeTitle = string.Empty;
            creditRow_Tax.Count = string.Empty;
            creditRow_Tax.Comment = "بابت تسویه" + "{" + "مالیات بر درآمد" + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";

            result.Add(creditRow_Tax);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------


            #endregion

            //==========================================================================================================================================================

            AccountingSettingsLegalFactorBL AccountingSettingsLegalFactorBL = new AccountingSettingsLegalFactorBL();
            List<AccountingSettingsLegalFactor> lst_AccountingSettingsLegalFactor = AccountingSettingsLegalFactorBL.Select();

            LegalFactorBL LegalFactorBL = new LegalFactorBL();
            List<LegalFactor> lst_LegalFactor = LegalFactorBL.Select();

            #region SettlementsLegalFactors

            foreach (var item in lst_SettlementsLegalFactors)
            {
                Models.DocViewModel Row_LegalFactors = new Models.DocViewModel();

                LegalFactor LegalFactor = lst_LegalFactor.First(q => q.ID == item.LegalFactorID);

                Row_LegalFactors.MoeinId = lst_AccountingSettingsLegalFactor.First(q => q.LegalFactorID == item.LegalFactorID).moeinID.ToString();
                Row_LegalFactors.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_LegalFactors.MoeinId)).FirstOrDefault().L_AccountTitle;
                Row_LegalFactors.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_LegalFactors.MoeinId)).FirstOrDefault().L_CountStatus;
                Row_LegalFactors.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_LegalFactors.MoeinId)).FirstOrDefault().L_CurrencyStatus;
                Row_LegalFactors.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_LegalFactors.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

                if (LegalFactor.KindID == 1) //مزایا
                {
                    Row_LegalFactors.Debit = item.Price;
                    Row_LegalFactors.Credit = 0;
                }
                else //کسر
                {
                    Row_LegalFactors.Debit = 0;
                    Row_LegalFactors.Credit = item.Price;
                }

                //حساب تفضیلی پرسنل
                Row_LegalFactors.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
                Row_LegalFactors.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

                //حساب تفضیلی مرکز هزینه
                try
                {
                    Row_LegalFactors.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                    Row_LegalFactors.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
                }
                catch (Exception ex)
                {
                    Row_LegalFactors.Tafzili2Id = "";
                    Row_LegalFactors.Tafzili2Title = "";
                }

                Row_LegalFactors.MadrakDate = Settlement.CreateDate;
                if (Settlement.ConfirmDate != null)
                    Row_LegalFactors.MadrakDate = (DateTime)Settlement.ConfirmDate;
                Hico.Common.DateConvert.GregorianToJalali(Row_LegalFactors.MadrakDate, out jy, out jm, out jd);
                Row_LegalFactors.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                Row_LegalFactors.Tafzili3Title = string.Empty;
                Row_LegalFactors.Tafzili4Title = string.Empty;
                Row_LegalFactors.Tafzili5Title = string.Empty;
                Row_LegalFactors.Tafzili6Title = string.Empty;
                Row_LegalFactors.MoeinDescriptionTitle = string.Empty;
                Row_LegalFactors.CurrencyTypeTitle = string.Empty;
                Row_LegalFactors.Count = string.Empty;

                Row_LegalFactors.Comment = "بابت تسویه حساب" + "{" + LegalFactor.Title + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";

                result.Add(Row_LegalFactors);

            }

            #endregion

            //==========================================================================================================================================================

            #region SettlementsLeaves

            foreach (var item in lst_SettlementsLeaves)
            {
                Models.DocViewModel Row_Leaves = new Models.DocViewModel();

                LegalFactor LegalFactor = lst_LegalFactor.First(q => q.ID == item.LegalFactorID);

                Row_Leaves.MoeinId = lst_AccountingSettingsLegalFactor.First(q => q.LegalFactorID == item.LegalFactorID).moeinID.ToString();
                Row_Leaves.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_Leaves.MoeinId)).FirstOrDefault().L_AccountTitle;
                Row_Leaves.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_Leaves.MoeinId)).FirstOrDefault().L_CountStatus;
                Row_Leaves.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_Leaves.MoeinId)).FirstOrDefault().L_CurrencyStatus;
                Row_Leaves.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(Row_Leaves.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

                if (LegalFactor.KindID == 1) //مزایا
                {
                    Row_Leaves.Debit = item.Price;
                    Row_Leaves.Credit = 0;
                }
                else //کسر
                {
                    Row_Leaves.Debit = 0;
                    Row_Leaves.Credit = item.Price;
                }

                //حساب تفضیلی پرسنل
                Row_Leaves.Tafzili1Id = dares_Settlement_Personnel.DetailedAccountList.First().DetailedCode;
                Row_Leaves.Tafzili1Title = dares_Settlement_Personnel.DetailedAccountList.First().DetailedTitle;

                //حساب تفضیلی مرکز هزینه
                try
                {
                    Row_Leaves.Tafzili2Id = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedCode;
                    Row_Leaves.Tafzili2Title = dares_Settlement_CostCenter.DetailedAccountList.First().DetailedTitle;
                }
                catch (Exception ex)
                {
                    Row_Leaves.Tafzili2Id = "";
                    Row_Leaves.Tafzili2Title = "";
                }

                Row_Leaves.MadrakDate = Settlement.CreateDate;
                if (Settlement.ConfirmDate != null)
                    Row_Leaves.MadrakDate = (DateTime)Settlement.ConfirmDate;
                Hico.Common.DateConvert.GregorianToJalali(Row_Leaves.MadrakDate, out jy, out jm, out jd);
                Row_Leaves.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                Row_Leaves.Tafzili3Title = string.Empty;
                Row_Leaves.Tafzili4Title = string.Empty;
                Row_Leaves.Tafzili5Title = string.Empty;
                Row_Leaves.Tafzili6Title = string.Empty;
                Row_Leaves.MoeinDescriptionTitle = string.Empty;
                Row_Leaves.CurrencyTypeTitle = string.Empty;
                Row_Leaves.Count = string.Empty;

                Row_Leaves.Comment = "بابت تسویه طلبه مرخصی" + "{" + LegalFactor.Title + "} {" + Settlement.Month.ToString() + "} {" + Settlement.Year.ToString() + "}";

                result.Add(Row_Leaves);

            }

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