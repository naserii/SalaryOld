using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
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
    public class PersonnelOptionController : Controller
    {
        // GET: PersonnelOption
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.Select().Where(q => q.IsPersonnel == true).ToList().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();


            TypeManagementBL type = new TypeManagementBL();
            ViewData["type"] = type.Select("PersonnelOption");

            TypeManagementBL type2 = new TypeManagementBL();
            ViewData["type2"] = type2.Select("PersonnelOption1");

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<PersonnelOption> lst = new List<PersonnelOption>();
            PersonnelOptionBL helper = new PersonnelOptionBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(PersonnelOption entity)
        {

            if (ModelState.IsValid)
            {
                PersonnelOptionBL helper = new PersonnelOptionBL();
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

        public ActionResult Update(PersonnelOption entity)
        {
            if (ModelState.IsValid)
            {
                PersonnelOptionBL helper = new PersonnelOptionBL();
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
        public ActionResult Destroy(PersonnelOption entity)
        {
            PersonnelOptionBL helper = new PersonnelOptionBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}