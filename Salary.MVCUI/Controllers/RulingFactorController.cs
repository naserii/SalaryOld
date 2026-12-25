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
    public class RulingFactorController : Controller
    {
        // GET: RulingFactor
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<RulingFactor> lst = new List<RulingFactor>();
            RulingFactorBL helper = new RulingFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }
        public ActionResult GetList2()
        {
            List<RulingFactor> lst = new List<RulingFactor>();
            RulingFactorBL helper = new RulingFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }
        [HttpPost]
        public ActionResult Create(RulingFactor entity)
        {
            if (ModelState.IsValid)
            {
                RulingFactorBL helper = new RulingFactorBL();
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
        public ActionResult Update(RulingFactor entity)
        {

            if (ModelState.IsValid)
            {
                RulingFactorBL helper = new RulingFactorBL();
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
        public ActionResult Destroy(RulingFactor entity)
        {
            RulingFactorBL helper = new RulingFactorBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}