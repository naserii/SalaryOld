using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class SalaryCalculationsController : Controller
    {
        // GET: SalaryCalculations
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();


            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<SalaryCalculations> lst = new List<SalaryCalculations>();
            Bussiness.SalaryCalculationsBL helper = new Bussiness.SalaryCalculationsBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create()
        {
            Bussiness.LegalFactorBL LegalFactorBL = new Bussiness.LegalFactorBL();
            ViewData["LegalFactor"] = LegalFactorBL.Select().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Title, Value = q.ID }).ToList();

            Bussiness.PaymentOptionBL PaymentOptionBL = new Bussiness.PaymentOptionBL();
            ViewData["PaymentOption"] = PaymentOptionBL.Select().First();

            return View();
        }

        public JsonResult GetSalaryCalculations(int Year, int Month, int PersonnelID)
        {
            Bussiness.SalaryCalculationsBL helper = new Bussiness.SalaryCalculationsBL();
            helper.Insert(Year, Month, PersonnelID, UserLoginUtility.GetUserID());
            Model.SalaryCalculations s = helper.Select(PersonnelID, Year, Month);
            return Json(s);
        }

        public ActionResult Destroy(int ID)
        {
            Bussiness.SalaryCalculationsBL helper = new Bussiness.SalaryCalculationsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult SaveSalaryCalculations_Peyments(int Year, int Month, int PersonnelID, long PeymentsDeduction, long PeymentsPayable)
        {
            Messages.Response result = new Messages.Response();
            Bussiness.SalaryCalculationsBL helper = new Bussiness.SalaryCalculationsBL();
            result = helper.Update_Peyments(Year, Month, PersonnelID, PeymentsDeduction, PeymentsPayable, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }


    }
}