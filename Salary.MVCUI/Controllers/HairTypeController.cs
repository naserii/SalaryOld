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
    public class HairTypeController : Controller
    {
        // GET: HairType
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<HairType> lst = new List<HairType>();
            HairTypeBL helper = new HairTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<HairType> lst = new List<HairType>();
            HairTypeBL helper = new HairTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(HairType entity)
        {
            if (ModelState.IsValid)
            {
                HairTypeBL helper = new HairTypeBL();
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
        public ActionResult Update(HairType entity)
        {
            
            
            if (ModelState.IsValid)
            {
                HairTypeBL helper = new HairTypeBL();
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
        public ActionResult Destroy(HairType entity)
        {
                HairTypeBL helper = new HairTypeBL();
                Messages.Response result = new Messages.Response();
                result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
                return MessageBox.Show(result.Message, result.MessageType);
           
        }


    }
}