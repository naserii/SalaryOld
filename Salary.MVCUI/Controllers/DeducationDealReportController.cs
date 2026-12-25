using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Messages;
using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class DeducationDealReportController : Controller
    {
        // GET: DeducationDealReport
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.Select().Where(q => q.IsPersonnel == true).ToList().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();

            DeducationDealTypeBL type = new DeducationDealTypeBL();
            ViewData["DeducationDealType"] = type.Select();


            return View();
        }
    }
}