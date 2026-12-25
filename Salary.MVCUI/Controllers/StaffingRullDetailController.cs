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
    public class StaffingRullDetailController : Controller
    {
        // GET: StaffingRullDetail
        public ActionResult Index(int StaffingRullingID)
        {
            StaffingRullingBL helper2 = new StaffingRullingBL();
            StaffingRulling sf = helper2.Select(StaffingRullingID);
            ViewData["sf"] = sf;

            RulingFactorBL type = new RulingFactorBL();
            ViewData["RulingFactor"] = type.Select();

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int StaffingRullingID)
        {
            List<StaffingRullDetail> lst = new List<StaffingRullDetail>();
            StaffingRullDetailBL helper = new StaffingRullDetailBL();
            lst = helper.Select(StaffingRullingID);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(StaffingRullDetail entity, int StaffingRullingID)
        {

            if (ModelState.IsValid)
            {
                StaffingRullDetailBL helper = new StaffingRullDetailBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID(), StaffingRullingID);
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(StaffingRullDetail entity)
        {
            if (ModelState.IsValid)
            {
                StaffingRullDetailBL helper = new StaffingRullDetailBL();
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
        public ActionResult Destroy(StaffingRullDetail entity)
        {
            StaffingRullDetailBL helper = new StaffingRullDetailBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}