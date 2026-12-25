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
    public class FunctionalFactorController : Controller
    {
        // GET: FunctionalFactor
        public ActionResult Index()
        {

            TypeManagementBL type = new TypeManagementBL();
            ViewData["type1"] = type.Select("FunctionalFactor");

            return View();
        }
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<FunctionalFactor> lst = new List<FunctionalFactor>();
            FunctionalFactorBL helper = new FunctionalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<FunctionalFactor> lst = new List<FunctionalFactor>();
            FunctionalFactorBL helper = new FunctionalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetListForLeaveCalculationSettings()
        {
            LeaveSetting LeaveSetting = new LeaveSetting();
            LeaveSettingBL helperLeaveSetting = new LeaveSettingBL();
            LeaveSetting = helperLeaveSetting.Select()[0];

            List<FunctionalFactor> lst = new List<FunctionalFactor>();
            FunctionalFactorBL helper = new FunctionalFactorBL();

            if (LeaveSetting.Format == (int)StaticData.LeaveSetting_Format.DayHourMinute)
                lst.Add(helper.Select(LeaveSetting.Day_FunctionalFactorID));
            else
                lst.Add(helper.Select(LeaveSetting.HourMinute_FunctionalFactorID));

            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }


        public ActionResult GetTimeList()
        {
            List<FunctionalFactor> lst = new List<FunctionalFactor>();
            FunctionalFactorBL helper = new FunctionalFactorBL();
            lst = helper.Select().Where(q => q.TypeID == (int)StaticData.FunctionalFactor_Type.Time).ToList();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetFunctionFactorByID(int FunctionalFactorID)
        {
            FunctionalFactor lst = new FunctionalFactor();
            FunctionalFactorBL helper = new FunctionalFactorBL();
            lst = helper.Select(FunctionalFactorID);
            if (lst != null)
                return Content(lst.TypeID.ToString());
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(FunctionalFactor entity)
        {


            if (ModelState.IsValid)
            {
                FunctionalFactorBL helper = new FunctionalFactorBL();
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
        public ActionResult Update(FunctionalFactor entity)
        {

            if (ModelState.IsValid)
            {
                FunctionalFactorBL helper = new FunctionalFactorBL();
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
        public ActionResult Destroy(FunctionalFactor entity)
        {
            FunctionalFactorBL helper = new FunctionalFactorBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);

        }
    }
}