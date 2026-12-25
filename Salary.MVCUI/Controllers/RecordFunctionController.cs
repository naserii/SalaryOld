using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Messages;
using Newtonsoft.Json.Linq;
using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class RecordFunctionController : Controller
    {
        // GET: RecordFunction
        public ActionResult Index()
        {

            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.Select().Where(q => q.IsPersonnel == true).ToList().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();


            FunctionalFactorBL ff = new FunctionalFactorBL();
            ViewData["FunctionalFactor"] = ff.Select();

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelID, int Year, int Month)
        {
            List<RecordFunction> lst = new List<RecordFunction>();
            RecordFunctionBL helper = new RecordFunctionBL();
            lst = helper.Select(PersonnelID, Year, Month);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(RecordFunction entity)
        {

            if (ModelState.IsValid)
            {
                RecordFunctionBL helper = new RecordFunctionBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(RecordFunction entity)
        {
            if (ModelState.IsValid)
            {
                RecordFunctionBL helper = new RecordFunctionBL();
                Messages.Response result = new Messages.Response();
                result = helper.Update(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show(result.Message, result.MessageType);
            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }
        public ActionResult Destroy(RecordFunction entity)
        {
            RecordFunctionBL helper = new RecordFunctionBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }



        public ActionResult GetYear()
        {
            List<TypeManagement> lst = new List<TypeManagement>();
            for (int i = 1350; i <= 1450; i++)
            {
                lst.Add(new TypeManagement() { ID = i, RelatedTable = "Year", Title = i.ToString(), Value = i });
            }

            return Json(lst, JsonRequestBehavior.AllowGet);

        }

        public ActionResult GetMonth()
        {
            List<TypeManagement> lst = new List<TypeManagement>();
            for (int i = 1; i <= 12; i++)
            {
                lst.Add(new TypeManagement() { ID = i, RelatedTable = "Month", Title = i.ToString(), Value = i });
            }

            return Json(lst, JsonRequestBehavior.AllowGet);

        }



    }
}