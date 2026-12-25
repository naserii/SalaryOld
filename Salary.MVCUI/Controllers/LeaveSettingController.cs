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
    public class LeaveSettingController : Controller
    {
        // GET: LeaveSetting
        public ActionResult Index()
        {
            List<LeaveSetting> lst = new List<LeaveSetting>();
            LeaveSettingBL helper = new LeaveSettingBL();
            lst = helper.Select();
            return View("Index", lst[0]);
        }

        [HttpPost]
        public ActionResult Update(LeaveSetting entity)
        {
            if (entity.Format == (int)StaticData.LeaveSetting_Format.HourMinute)
            {
                entity.Day_FunctionalFactorID = 0;
                ModelState.Remove("Day_FunctionalFactorID");
            }

            if (ModelState.IsValid)
            {
                LeaveSettingBL helper = new LeaveSettingBL();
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
    }
}