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
    public class SettlementsController : Controller
    {
        //SettlementsAccounting
        // GET: Settlements
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();

           
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<Settlements> lst = new List<Settlements>();
            Bussiness.SettlementsBL helper = new Bussiness.SettlementsBL();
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

            return View();
        }
        
        public JsonResult GetSettlements(int Year, int Month, int PersonnelID)
        {
            Bussiness.SettlementsBL helper = new Bussiness.SettlementsBL();
            helper.Insert(Year, Month, PersonnelID, UserLoginUtility.GetUserID());
            Model.Settlements s = helper.Select(PersonnelID, Year, Month);
            return Json(s);
        }

        public ActionResult Destroy(int ID)
        {
            Bussiness.SettlementsBL helper = new Bussiness.SettlementsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }
    }
}