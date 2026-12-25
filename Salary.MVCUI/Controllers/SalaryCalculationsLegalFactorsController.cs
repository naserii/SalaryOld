using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Salary.MVCUI.Controllers
{
    public class SalaryCalculationsLegalFactorsController : Controller
    {
        // GET: SalaryCalculationsLegalFactors
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int ContinutyID, int PersonnelID, int Year, int Month)
        {
            List<SalaryCalculationsLegalFactors> lst = new List<SalaryCalculationsLegalFactors>();
            Bussiness.SalaryCalculationsLegalFactorsBL helper = new Bussiness.SalaryCalculationsLegalFactorsBL();
            lst = helper.Select(ContinutyID, PersonnelID, Year, Month);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(SalaryCalculationsLegalFactors entity)
        {
            SalaryCalculationsLegalFactorsBL helper = new SalaryCalculationsLegalFactorsBL();
            Messages.Response result = new Messages.Response();

            LegalFactorBL LegalFactorBL = new LegalFactorBL();
            LegalFactor lf = LegalFactorBL.SelectByID(entity.LegalFactorID);
            if (lf.KindID == 1) //مزايا
            {

            }

            if (lf.KindID == 2) //كسورات
            {
                entity.Price = entity.Price * -1;
            }

            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(SalaryCalculationsLegalFactors entity)
        {
            SalaryCalculationsLegalFactorsBL helper = new SalaryCalculationsLegalFactorsBL();
            Messages.Response result = new Messages.Response();

            LegalFactorBL LegalFactorBL = new LegalFactorBL();
            LegalFactor lf = LegalFactorBL.SelectByID(entity.LegalFactorID);
            if (lf.KindID == 1) //مزايا
            {

            }

            if (lf.KindID == 2) //كسورات
            {
                entity.Price = entity.Price * -1;
            }

            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            SalaryCalculationsLegalFactorsBL helper = new SalaryCalculationsLegalFactorsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);

        }

        public ActionResult GetPrice(int LegalFactorID, int PersonnelID, int Year, int Month)
        {
            LegalFactorBL LegalFactorBL = new LegalFactorBL();
            LegalFactor lf = LegalFactorBL.SelectByID(LegalFactorID);

            StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
            StaffingRulling sr = null;

            EmploymentSentence es = null;
            EmploymentSentenceBL EmploymentSentenceBL = new EmploymentSentenceBL();

            try
            {
                sr = StaffingRullingBL.SelectByPersonnelID(PersonnelID);
                es = EmploymentSentenceBL.Select(LegalFactorID, sr.HairTypeID);
            }
            catch (Exception ex)
            {
                return Content("1;0");
            }

            if (es.NatureID == 2) //محاسباتی
            {
                long Price = 0;

                string Code = Calculator.RenderCode(Year, Month, PersonnelID, es.Formula);
                Price = Calculator.Calculate(Code);

                return Content("2;" + Price.ToString());
            }
            else //ازاد
            {
                return Content("1;0");
            }

        }

    }
}