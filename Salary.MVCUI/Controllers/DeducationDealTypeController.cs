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
    public class DeducationDealTypeController : Controller
    {
        // GET: DeducationDealType
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<DeducationDealType> lst = new List<DeducationDealType>();
            DeducationDealTypeBL helper = new DeducationDealTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<DeducationDealType> lst = new List<DeducationDealType>();
            DeducationDealTypeBL helper = new DeducationDealTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(DeducationDealType entity)
        {


            if (ModelState.IsValid)
            {
                DeducationDealTypeBL helper = new DeducationDealTypeBL();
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
        public ActionResult Update(DeducationDealType entity)
        {

            if (ModelState.IsValid)
            {
                DeducationDealTypeBL helper = new DeducationDealTypeBL();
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
        public ActionResult Destroy(DeducationDealType entity)
        {
            DeducationDealTypeBL helper = new DeducationDealTypeBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);

        }
    }
}