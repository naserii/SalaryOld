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
    public class ConfirmSalaryCalculationsController : Controller
    {
        // GET: ConfirmSalaryCalculations
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();


            return View();
        }

        public ActionResult Update(int ID, string ConfirmDateStr)
        {
            Bussiness.SalaryCalculationsBL helper = new Bussiness.SalaryCalculationsBL();
            Messages.Response result = new Messages.Response();
            DateTime ConfirmDate = Hico.Common.DateConvert.JalaliToGregorian(ConfirmDateStr);
            result = helper.Confirm(ID, ConfirmDate, true, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }
    }
}