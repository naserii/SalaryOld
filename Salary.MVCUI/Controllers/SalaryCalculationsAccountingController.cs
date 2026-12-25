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
    public class SalaryCalculationsAccountingController : Controller
    {
        // GET: SalaryCalculationsAccounting
        public ActionResult Index(int ID)
        {
            SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
            SalaryCalculations SalaryCalculation = SalaryCalculationsBL.Select(ID);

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
            Doc.SalaryCalculationID = ID.ToString();
            var user = UserLoginUtility.GetUser();
            Doc.Issuer = user.NaturalPerson.Name + " " + user.NaturalPerson.Family;

            return View(Doc);
        }

        public ActionResult SalaryCalculationsDocGetItems([DataSourceRequest] DataSourceRequest dsRequest, int ID, bool aggregation)
        {
            int jy, jm, jd;

            List<Models.DocViewModel> result = new List<Models.DocViewModel>();

            AccountingSettingsBL AccountingSettingsBL = new AccountingSettingsBL();
            AccountingSettings AccountingSettings = AccountingSettingsBL.Select();

            SalaryCalculationsBL SalaryCalculationsBL = new SalaryCalculationsBL();
            SalaryCalculations SalaryCalculation = SalaryCalculationsBL.Select(ID);

            SalaryCalculationsTaxBL SalaryCalculationsTaxBL = new SalaryCalculationsTaxBL();
            SalaryCalculationsTax SalaryCalculationTax = SalaryCalculationsTaxBL.Select(SalaryCalculation.PersonnelID, SalaryCalculation.Year, SalaryCalculation.Month);

            SalaryCalculationsInsuranceBL SalaryCalculationsInsuranceBL = new SalaryCalculationsInsuranceBL();
            SalaryCalculationsInsurance SalaryCalculationInsurance = SalaryCalculationsInsuranceBL.Select(SalaryCalculation.PersonnelID, SalaryCalculation.Year, SalaryCalculation.Month);

            SalaryCalculationsLegalFactorsBL SalaryCalculationsLegalFactorsBL = new SalaryCalculationsLegalFactorsBL();
            List<SalaryCalculationsLegalFactors> lst_SalaryCalculationsLegalFactors = SalaryCalculationsLegalFactorsBL.Select(SalaryCalculation.PersonnelID, SalaryCalculation.Year, SalaryCalculation.Month);

            SalaryCalculationsDeductionDealsBL SalaryCalculationsDeductionDealsBL = new SalaryCalculationsDeductionDealsBL();
            List<SalaryCalculationsDeductionDeals> lst_SalaryCalculationsDeductionDeals = SalaryCalculationsDeductionDealsBL.Select(SalaryCalculation.PersonnelID, SalaryCalculation.Year, SalaryCalculation.Month);

            PersonnelOptionBL PersonnelOptionBL = new PersonnelOptionBL();
            PersonnelOption PersonnelOption = PersonnelOptionBL.SelectByPersonnelID(SalaryCalculation.PersonnelID);

            StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
            StaffingRulling StaffingRulling = StaffingRullingBL.SelectByPersonnelID(SalaryCalculation.PersonnelID);

            AccountingServiceClient.AccountingServiceClient AccountingClient = new AccountingServiceClient.AccountingServiceClient();
            LedgerRespone MoeinInfo = AccountingClient.LedgerGetTotalInfo();

            //گرفتن تفضیلی طرف حساب
            //حساب تفضیلی پرسنل
            DetailedAccountRespone dares_SalaryCalculation_Personnel = new DetailedAccountRespone();
            DetailedAccountRequest dareq_SalaryCalculation_Personnel = new DetailedAccountRequest() { ID = SalaryCalculation.PersonnelID, Type = 0 };
            dares_SalaryCalculation_Personnel = AccountingClient.GetDetailedCodeByID(dareq_SalaryCalculation_Personnel);

            //حساب تفضیلی مرکز هزینه
            DetailedAccountRespone dares_SalaryCalculation_CostCenter = new DetailedAccountRespone();
            DetailedAccountRequest dareq_SalaryCalculation_CostCenter = new DetailedAccountRequest() { ID = StaffingRulling.CostCenterID, Type = 0 };
            dares_SalaryCalculation_CostCenter = AccountingClient.GetDetailedCodeByID(dareq_SalaryCalculation_CostCenter);

            //==========================================================================================================================================================

            #region SalaryCalculation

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
            creditRow.Credit = SalaryCalculation.Payable;

            //حساب تفضیلی پرسنل
            creditRow.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                creditRow.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow.Tafzili2Id = "";
                creditRow.Tafzili2Title = "";
            }


            creditRow.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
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

            debitRow.Debit = SalaryCalculation.Deduction;
            debitRow.Credit = 0;

            //حساب تفضیلی پرسنل
            debitRow.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            debitRow.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                debitRow.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                debitRow.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                debitRow.Tafzili2Id = "";
                debitRow.Tafzili2Title = "";
            }

            debitRow.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                debitRow.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(debitRow.MadrakDate, out jy, out jm, out jd);
            debitRow.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            debitRow.Tafzili3Title = string.Empty;
            debitRow.Tafzili4Title = string.Empty;
            debitRow.Tafzili5Title = string.Empty;
            debitRow.Tafzili6Title = string.Empty;
            debitRow.MoeinDescriptionTitle = string.Empty;
            debitRow.CurrencyTypeTitle = string.Empty;
            debitRow.Count = string.Empty;
            debitRow.Comment = "بابت" + "{" + "خالص پرداختی" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";


            result.Add(debitRow);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================

            #region SalaryCalculationPeymentsDeduction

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
            creditRow_PeymentsDeduction.Credit = SalaryCalculation.PeymentsDeduction;

            //حساب تفضیلی پرسنل
            creditRow_PeymentsDeduction.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_PeymentsDeduction.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                creditRow_PeymentsDeduction.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow_PeymentsDeduction.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow_PeymentsDeduction.Tafzili2Id = "";
                creditRow_PeymentsDeduction.Tafzili2Title = "";
            }

            creditRow_PeymentsDeduction.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_PeymentsDeduction.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_PeymentsDeduction.MadrakDate, out jy, out jm, out jd);
            creditRow_PeymentsDeduction.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_PeymentsDeduction.Tafzili3Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili4Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili5Title = string.Empty;
            creditRow_PeymentsDeduction.Tafzili6Title = string.Empty;
            creditRow_PeymentsDeduction.MoeinDescriptionTitle = string.Empty;
            creditRow_PeymentsDeduction.CurrencyTypeTitle = string.Empty;
            creditRow_PeymentsDeduction.Count = string.Empty;
            creditRow_PeymentsDeduction.Comment = "بابت" + "{" + "کسر پرداخت" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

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

            debitRow_PeymentsDeduction.Debit = SalaryCalculation.PeymentsPayable;
            debitRow_PeymentsDeduction.Credit = 0;

            //حساب تفضیلی پرسنل
            debitRow_PeymentsDeduction.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            debitRow_PeymentsDeduction.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                debitRow_PeymentsDeduction.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                debitRow_PeymentsDeduction.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                debitRow_PeymentsDeduction.Tafzili2Id = "";
                debitRow_PeymentsDeduction.Tafzili2Title = "";
            }

            debitRow_PeymentsDeduction.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                debitRow_PeymentsDeduction.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(debitRow_PeymentsDeduction.MadrakDate, out jy, out jm, out jd);
            debitRow_PeymentsDeduction.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            debitRow_PeymentsDeduction.Tafzili3Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili4Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili5Title = string.Empty;
            debitRow_PeymentsDeduction.Tafzili6Title = string.Empty;
            debitRow_PeymentsDeduction.MoeinDescriptionTitle = string.Empty;
            debitRow_PeymentsDeduction.CurrencyTypeTitle = string.Empty;
            debitRow_PeymentsDeduction.Count = string.Empty;
            debitRow_PeymentsDeduction.Comment = "بابت" + "{" + "اضافه پرداخت" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";


            result.Add(debitRow_PeymentsDeduction);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================

            #region SalaryCalculationTax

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
            creditRow_Tax.Credit = SalaryCalculationTax.TotalTaxPrice;

            //حساب تفضیلی پرسنل
            creditRow_Tax.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Tax.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            creditRow_Tax.Tafzili2Id = "";
            creditRow_Tax.Tafzili2Title = "";

            creditRow_Tax.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Tax.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Tax.MadrakDate, out jy, out jm, out jd);
            creditRow_Tax.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Tax.Tafzili3Title = string.Empty;
            creditRow_Tax.Tafzili4Title = string.Empty;
            creditRow_Tax.Tafzili5Title = string.Empty;
            creditRow_Tax.Tafzili6Title = string.Empty;
            creditRow_Tax.MoeinDescriptionTitle = string.Empty;
            creditRow_Tax.CurrencyTypeTitle = string.Empty;
            creditRow_Tax.Count = string.Empty;
            creditRow_Tax.Comment = "بابت" + "{" + "مالیات بر دستمزد" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

            result.Add(creditRow_Tax);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------


            #endregion

            //==========================================================================================================================================================

            #region SalaryCalculationInsurance

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow_Insurance1 = new Models.DocViewModel();

            //معین حساب پرداختنی بیمه سهم پرسنل 
            creditRow_Insurance1.MoeinId = AccountingSettings.PersonnelInsuranceContribution_PayableAccount_moeinID.ToString();
            creditRow_Insurance1.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance1.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Insurance1.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance1.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Insurance1.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance1.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Insurance1.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance1.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Insurance1.Debit = 0;
            creditRow_Insurance1.Credit = SalaryCalculationInsurance.PersonnelShareInsurancePrice;

            //حساب تفضیلی پرسنل
            creditRow_Insurance1.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Insurance1.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            creditRow_Insurance1.Tafzili2Id = "";
            creditRow_Insurance1.Tafzili2Title = "";

            creditRow_Insurance1.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Insurance1.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Insurance1.MadrakDate, out jy, out jm, out jd);
            creditRow_Insurance1.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Insurance1.Tafzili3Title = string.Empty;
            creditRow_Insurance1.Tafzili4Title = string.Empty;
            creditRow_Insurance1.Tafzili5Title = string.Empty;
            creditRow_Insurance1.Tafzili6Title = string.Empty;
            creditRow_Insurance1.MoeinDescriptionTitle = string.Empty;
            creditRow_Insurance1.CurrencyTypeTitle = string.Empty;
            creditRow_Insurance1.Count = string.Empty;
            creditRow_Insurance1.Comment = "بابت" + "{" + "پرداخت بیمه سهم پرسنل" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

            result.Add(creditRow_Insurance1);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow_Insurance2 = new Models.DocViewModel();

            //حساب پرداختنی بیمه بیکاری 
            creditRow_Insurance2.MoeinId = AccountingSettings.UnemploymentInsurance_PayableAccount_moeinID.ToString();
            creditRow_Insurance2.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance2.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Insurance2.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance2.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Insurance2.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance2.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Insurance2.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance2.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Insurance2.Debit = 0;
            creditRow_Insurance2.Credit = SalaryCalculationInsurance.UnemploymentInsurancePrice;

            //حساب تفضیلی پرسنل
            creditRow_Insurance2.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Insurance2.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            creditRow_Insurance2.Tafzili2Id = "";
            creditRow_Insurance2.Tafzili2Title = "";

            creditRow_Insurance2.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Insurance2.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Insurance2.MadrakDate, out jy, out jm, out jd);
            creditRow_Insurance2.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Insurance2.Tafzili3Title = string.Empty;
            creditRow_Insurance2.Tafzili4Title = string.Empty;
            creditRow_Insurance2.Tafzili5Title = string.Empty;
            creditRow_Insurance2.Tafzili6Title = string.Empty;
            creditRow_Insurance2.MoeinDescriptionTitle = string.Empty;
            creditRow_Insurance2.CurrencyTypeTitle = string.Empty;
            creditRow_Insurance2.Count = string.Empty;
            creditRow_Insurance2.Comment = "بابت" + "{" + "پرداخت بیمه بیکاری" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

            result.Add(creditRow_Insurance2);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بستانکار
            Models.DocViewModel creditRow_Insurance3 = new Models.DocViewModel();

            //معین حساب هزینه بیمه سهم کارفرما 
            creditRow_Insurance3.MoeinId = AccountingSettings.EmployerInsuranceContribution_CostAccount_moeinID.ToString();
            creditRow_Insurance3.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance3.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Insurance3.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance3.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Insurance3.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance3.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Insurance3.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance3.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Insurance3.Debit = 0;
            creditRow_Insurance3.Credit = SalaryCalculationInsurance.EmployerShareInsurancePrice;

            //حساب تفضیلی پرسنل
            creditRow_Insurance3.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Insurance3.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            creditRow_Insurance3.Tafzili2Id = "";
            creditRow_Insurance3.Tafzili2Title = "";

            creditRow_Insurance3.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Insurance3.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Insurance3.MadrakDate, out jy, out jm, out jd);
            creditRow_Insurance3.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Insurance3.Tafzili3Title = string.Empty;
            creditRow_Insurance3.Tafzili4Title = string.Empty;
            creditRow_Insurance3.Tafzili5Title = string.Empty;
            creditRow_Insurance3.Tafzili6Title = string.Empty;
            creditRow_Insurance3.MoeinDescriptionTitle = string.Empty;
            creditRow_Insurance3.CurrencyTypeTitle = string.Empty;
            creditRow_Insurance3.Count = string.Empty;
            creditRow_Insurance3.Comment = "بابت" + "{" + "پرداخت بیمه سهم کارفرما" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

            result.Add(creditRow_Insurance3);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بدهکار
            Models.DocViewModel creditRow_Insurance4 = new Models.DocViewModel();

            //حساب هزینه بیمه بیکاری 
            creditRow_Insurance4.MoeinId = AccountingSettings.UnemploymentInsurance_CostAccount_moeinID.ToString();
            creditRow_Insurance4.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance4.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Insurance4.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance4.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Insurance4.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance4.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Insurance4.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance4.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Insurance4.Debit = SalaryCalculationInsurance.UnemploymentInsurancePrice;
            creditRow_Insurance4.Credit = 0;

            //حساب تفضیلی پرسنل
            creditRow_Insurance4.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Insurance4.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                creditRow_Insurance4.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow_Insurance4.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow_Insurance4.Tafzili2Id = "";
                creditRow_Insurance4.Tafzili2Title = "";
            }

            creditRow_Insurance4.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Insurance4.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Insurance4.MadrakDate, out jy, out jm, out jd);
            creditRow_Insurance4.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Insurance4.Tafzili3Title = string.Empty;
            creditRow_Insurance4.Tafzili4Title = string.Empty;
            creditRow_Insurance4.Tafzili5Title = string.Empty;
            creditRow_Insurance4.Tafzili6Title = string.Empty;
            creditRow_Insurance4.MoeinDescriptionTitle = string.Empty;
            creditRow_Insurance4.CurrencyTypeTitle = string.Empty;
            creditRow_Insurance4.Count = string.Empty;
            creditRow_Insurance4.Comment = "بابت" + "{" + "هزینه بیمه بیکاری" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";


            result.Add(creditRow_Insurance4);

            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            //ردیف بدهکار
            Models.DocViewModel creditRow_Insurance5 = new Models.DocViewModel();

            //حساب هزینه بیمه سهم کارفرما 
            creditRow_Insurance5.MoeinId = AccountingSettings.EmployerInsuranceContribution_CostAccount_moeinID.ToString();
            creditRow_Insurance5.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance5.MoeinId)).FirstOrDefault().L_AccountTitle;
            creditRow_Insurance5.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance5.MoeinId)).FirstOrDefault().L_CountStatus;
            creditRow_Insurance5.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance5.MoeinId)).FirstOrDefault().L_CurrencyStatus;
            creditRow_Insurance5.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_Insurance5.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

            creditRow_Insurance5.Debit = SalaryCalculationInsurance.EmployerShareInsurancePrice;
            creditRow_Insurance5.Credit = 0;

            //حساب تفضیلی پرسنل
            creditRow_Insurance5.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
            creditRow_Insurance5.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

            //حساب تفضیلی مرکز هزینه
            try
            {
                creditRow_Insurance5.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                creditRow_Insurance5.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
            }
            catch (Exception ex)
            {
                creditRow_Insurance5.Tafzili2Id = "";
                creditRow_Insurance5.Tafzili2Title = "";
            }

            creditRow_Insurance5.MadrakDate = SalaryCalculation.CreateDate;
            if (SalaryCalculation.ConfirmDate != null)
                creditRow_Insurance5.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
            Hico.Common.DateConvert.GregorianToJalali(creditRow_Insurance5.MadrakDate, out jy, out jm, out jd);
            creditRow_Insurance5.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            creditRow_Insurance5.Tafzili3Title = string.Empty;
            creditRow_Insurance5.Tafzili4Title = string.Empty;
            creditRow_Insurance5.Tafzili5Title = string.Empty;
            creditRow_Insurance5.Tafzili6Title = string.Empty;
            creditRow_Insurance5.MoeinDescriptionTitle = string.Empty;
            creditRow_Insurance5.CurrencyTypeTitle = string.Empty;
            creditRow_Insurance5.Count = string.Empty;
            creditRow_Insurance5.Comment = "بابت" + "{" + "هزینه بیمه بیکاری سهم کارفرما" + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";


            result.Add(creditRow_Insurance5);


            //----------------------------------------------------------------------------------------------------------------------------------------------------------

            #endregion

            //==========================================================================================================================================================

            #region SalaryCalculationsDeductionDeals

            DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
            List<DeducationDealType> lst_DeducationDealType = DeducationDealTypeBL.Select();

            AccountingSettingsDeductionDealBL AccountingSettingsDeductionDealBL = new AccountingSettingsDeductionDealBL();
            List<AccountingSettingsDeductionDeal> lst_AccountingSettingsDeductionDeal = AccountingSettingsDeductionDealBL.Select();

            DeducationDealBL DeducationDealBL = new DeducationDealBL();
            DeducationDealDetailBL DeducationDealDetailBL = new DeducationDealDetailBL();

            foreach (var item in lst_SalaryCalculationsDeductionDeals)
            {
                //ردیف بستانکار
                Models.DocViewModel creditRow_DeductionDeals = new Models.DocViewModel();

                DeducationDeal dd = DeducationDealBL.Select(item.DeducationDealID);
                DeducationDealDetail ddd = DeducationDealDetailBL.SelectByID(item.DeducationDealDetailID);

                creditRow_DeductionDeals.MoeinId = lst_AccountingSettingsDeductionDeal.First(q => q.DeducationDealTypeID == dd.DeducationDealTypelID).moeinID.ToString();
                creditRow_DeductionDeals.MoeinTitle = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_DeductionDeals.MoeinId)).FirstOrDefault().L_AccountTitle;
                creditRow_DeductionDeals.IsTedadi = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_DeductionDeals.MoeinId)).FirstOrDefault().L_CountStatus;
                creditRow_DeductionDeals.IsCurrency = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_DeductionDeals.MoeinId)).FirstOrDefault().L_CurrencyStatus;
                creditRow_DeductionDeals.IsRelationByMadrakNo = MoeinInfo.ledgerInfoList.Where(x => x.L_ID == Int32.Parse(creditRow_DeductionDeals.MoeinId)).FirstOrDefault().L_DocumentNumberStatus;

                creditRow_DeductionDeals.Debit = 0;
                creditRow_DeductionDeals.Credit = item.Price;

                //حساب تفضیلی پرسنل
                creditRow_DeductionDeals.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
                creditRow_DeductionDeals.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

                creditRow_DeductionDeals.Tafzili2Id = "";
                creditRow_DeductionDeals.Tafzili2Title = "";

                creditRow_DeductionDeals.MadrakDate = SalaryCalculation.CreateDate;
                if (SalaryCalculation.ConfirmDate != null)
                    creditRow_DeductionDeals.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
                Hico.Common.DateConvert.GregorianToJalali(creditRow_DeductionDeals.MadrakDate, out jy, out jm, out jd);
                creditRow_DeductionDeals.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                creditRow_DeductionDeals.Tafzili3Title = string.Empty;
                creditRow_DeductionDeals.Tafzili4Title = string.Empty;
                creditRow_DeductionDeals.Tafzili5Title = string.Empty;
                creditRow_DeductionDeals.Tafzili6Title = string.Empty;
                creditRow_DeductionDeals.MoeinDescriptionTitle = string.Empty;
                creditRow_DeductionDeals.CurrencyTypeTitle = string.Empty;
                creditRow_DeductionDeals.Count = string.Empty;

                string typename = lst_DeducationDealType.First(q => q.ID == dd.DeducationDealTypelID).Title;
                creditRow_DeductionDeals.Comment = "بابت" + "{" + "بایت قسط شماره" + "{" + ddd.InstallmentNumber.ToString() + "}" + typename + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

                result.Add(creditRow_DeductionDeals);
            }

            #endregion

            //==========================================================================================================================================================

            #region SalaryCalculationsLegalFactors


            AccountingSettingsLegalFactorBL AccountingSettingsLegalFactorBL = new AccountingSettingsLegalFactorBL();
            List<AccountingSettingsLegalFactor> lst_AccountingSettingsLegalFactor = AccountingSettingsLegalFactorBL.Select();

            LegalFactorBL LegalFactorBL = new LegalFactorBL();
            List<LegalFactor> lst_LegalFactor = LegalFactorBL.Select();

            foreach (var item in lst_SalaryCalculationsLegalFactors)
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
                Row_LegalFactors.Tafzili1Id = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedCode;
                Row_LegalFactors.Tafzili1Title = dares_SalaryCalculation_Personnel.DetailedAccountList.First().DetailedTitle;

                //حساب تفضیلی مرکز هزینه
                try
                {
                    Row_LegalFactors.Tafzili2Id = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedCode;
                    Row_LegalFactors.Tafzili2Title = dares_SalaryCalculation_CostCenter.DetailedAccountList.First().DetailedTitle;
                }
                catch (Exception ex)
                {

                    Row_LegalFactors.Tafzili2Id = "";
                    Row_LegalFactors.Tafzili2Title = "";
                }

                Row_LegalFactors.MadrakDate = SalaryCalculation.CreateDate;
                if (SalaryCalculation.ConfirmDate != null)
                    Row_LegalFactors.MadrakDate = (DateTime)SalaryCalculation.ConfirmDate;
                Hico.Common.DateConvert.GregorianToJalali(Row_LegalFactors.MadrakDate, out jy, out jm, out jd);
                Row_LegalFactors.MadrakDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                Row_LegalFactors.Tafzili3Title = string.Empty;
                Row_LegalFactors.Tafzili4Title = string.Empty;
                Row_LegalFactors.Tafzili5Title = string.Empty;
                Row_LegalFactors.Tafzili6Title = string.Empty;
                Row_LegalFactors.MoeinDescriptionTitle = string.Empty;
                Row_LegalFactors.CurrencyTypeTitle = string.Empty;
                Row_LegalFactors.Count = string.Empty;

                Row_LegalFactors.Comment = "بابت" + "{" + LegalFactor.Title + "} {" + SalaryCalculation.Month.ToString() + "} {" + SalaryCalculation.Year.ToString() + "}";

                result.Add(Row_LegalFactors);

            }

            #endregion  

            //==========================================================================================================================================================
            if (aggregation)//تجمیع سند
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
            return Json(result.ToDataSourceResult(dsRequest));
        }

    }
}