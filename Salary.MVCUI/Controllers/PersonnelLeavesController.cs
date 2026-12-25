using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Salary.MVCUI.Controllers
{
    public class PersonnelLeavesController : Controller
    {
        // GET: PersonnelLeaves
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelID, int Year)
        {
            List<PersonnelLeaves> lst = new List<PersonnelLeaves>();
            Bussiness.PersonnelLeavesBL helper = new Bussiness.PersonnelLeavesBL();
            lst = helper.Select(PersonnelID, Year);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(PersonnelLeaves entity)
        {

            Bussiness.PersonnelLeavesBL helper = new Bussiness.PersonnelLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(PersonnelLeaves entity)
        {
            Bussiness.PersonnelLeavesBL helper = new Bussiness.PersonnelLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            Bussiness.PersonnelLeavesBL helper = new Bussiness.PersonnelLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult GetPersonnelThisMonthLeave(int PersonnelID, int Year, int Month)
        {
            Bussiness.LeaveSettingBL LeaveSettingBL = new Bussiness.LeaveSettingBL();
            LeaveSetting LeaveSetting = LeaveSettingBL.Select().First();

            Bussiness.RecordFunctionBL RecordFunctionBL = new Bussiness.RecordFunctionBL();
            List<RecordFunction> lstDay = new List<RecordFunction>();
            List<RecordFunction> lstHour = new List<RecordFunction>();
            List<RecordFunction> lstMin = new List<RecordFunction>();

            if (LeaveSetting.Format == (int)StaticData.LeaveSetting_Format.DayHourMinute)
                lstDay = RecordFunctionBL.Select(PersonnelID, Year, Month, LeaveSetting.Day_FunctionalFactorID);

            lstHour = RecordFunctionBL.Select(PersonnelID, Year, Month, LeaveSetting.HourMinute_FunctionalFactorID);
            lstMin = lstHour;

            int sum_day = lstDay.Sum(q => q.Hour);
            int sum_hour = lstHour.Sum(q => q.Hour);
            int sum_min = lstMin.Sum(q => q.Min);

            int total = sum_min + (sum_hour * 60) + (sum_day * LeaveSetting.EachDayEquivalent * 60); ;

            return Content(total.ToString());
        }

        public ActionResult GetPersonnelRemainLeave(int PersonnelID, int Year, int Month)
        {
            Bussiness.LeaveSettingBL LeaveSettingBL = new Bussiness.LeaveSettingBL();
            LeaveSetting LeaveSetting = LeaveSettingBL.Select().First();

            Bussiness.PersonnelLeavesBL helper = new Bussiness.PersonnelLeavesBL();
            PersonnelLeaves last = helper.SelectLast(PersonnelID);

            Bussiness.SettlementsBL SettlementsBL = new Bussiness.SettlementsBL();

            int total = 0;
            if (!SettlementsBL.HasSettlement(PersonnelID,  Year, Month))
            {
                if (LeaveSetting.Format == (int)StaticData.LeaveSetting_Format.DayHourMinute)
                    total = last.QuestLeaveMin + (last.QuestLeaveHour * 60) + (last.QuestLeaveDay * LeaveSetting.EachDayEquivalent * 60);

                if (LeaveSetting.Format == (int)StaticData.LeaveSetting_Format.HourMinute)
                    total = last.QuestLeaveMin + (last.QuestLeaveHour * 60);
            }

            return Content(total.ToString());
        }
    }
}