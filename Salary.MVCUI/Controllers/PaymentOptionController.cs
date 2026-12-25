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
    public class PaymentOptionController : Controller
    {
        // GET: PaymentOption
        public ActionResult Index()
        {
            List<PaymentOption> lst = new List<PaymentOption>();
            PaymentOptionBL helper = new PaymentOptionBL();
            lst = helper.Select();
            return View("Index", lst[0]);
        }
        
        public ActionResult GetList()
        {
            List<PaymentOption> lst = new List<PaymentOption>();
            PaymentOptionBL helper = new PaymentOptionBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }
        [HttpPost]
        public ActionResult Update(PaymentOption entity)
        {
            if (ModelState.IsValid)
            {
                PaymentOptionBL helper = new PaymentOptionBL();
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
        public ActionResult Destroy(PaymentOption entity)
        {
            PaymentOptionBL helper = new PaymentOptionBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}