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
    public class LegalFactorController : Controller
    {
        // GET: LegalFactor
        public ActionResult Index()
        {
            TypeManagementBL type = new TypeManagementBL();
            ViewData["type"] = type.Select("LegalFactor");

            TypeManagementBL type2 = new TypeManagementBL();
            ViewData["type2"] = type2.Select("LegalFactor1");

            TypeManagementBL type3 = new TypeManagementBL();
            ViewData["type3"] = type3.Select("LegalFactor2");

            TypeManagementBL type4 = new TypeManagementBL();
            ViewData["type4"] = type.Select("LegalFactor3");

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<LegalFactor> lst = new List<LegalFactor>();
            LegalFactorBL helper = new LegalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<LegalFactor> lst = new List<LegalFactor>();
            LegalFactorBL helper = new LegalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList3(int TypeID)
        {
            List<LegalFactor> lst = new List<LegalFactor>();
            LegalFactorBL helper = new LegalFactorBL();
            lst = helper.Select(TypeID);
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList4(int ContinutyID)
        {
            List<LegalFactor> lst = new List<LegalFactor>();
            LegalFactorBL helper = new LegalFactorBL();
            lst = helper.Select().Where(q => q.ContinutyID == ContinutyID).ToList();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(LegalFactor entity)
        {

            if (ModelState.IsValid)
            {
                LegalFactorBL helper = new LegalFactorBL();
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

        public ActionResult Update(LegalFactor entity)
        {
            if (ModelState.IsValid)
            {
                LegalFactorBL helper = new LegalFactorBL();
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
        public ActionResult Destroy(LegalFactor entity)
        {
            LegalFactorBL helper = new LegalFactorBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}