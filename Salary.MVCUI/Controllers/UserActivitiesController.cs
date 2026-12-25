using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class UserActivitiesController : Controller
    {
        // GET: UserActivities
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, string UserID, string TableName, string BeginDate, string EndDate, string RecordID)
        {
            List<Model.DBLogs> lst = new List<Model.DBLogs>();
            Bussiness.DBLogsBL helper = new Bussiness.DBLogsBL();

            long? Recordid = null;
            if (RecordID != "" && RecordID != null)
            {
                Recordid = Convert.ToInt64(RecordID);
            }

            DateTime? bd = null;
            if (BeginDate != "" && BeginDate != null)
            {
                bd = Hico.Common.DateConvert.JalaliToGregorian(BeginDate);
            }

            DateTime? ed = null;
            if (EndDate != "" && EndDate != null)
            {
                ed = Hico.Common.DateConvert.JalaliToGregorian(EndDate);
            }

            int? uid = null;
            if (UserID != "" && UserID != null)
            {
                uid = Convert.ToInt32(UserID);
            }

            lst = helper.Select(uid, TableName, bd, ed, Recordid);
            var result = lst.ToTreeDataSourceResult(dsRequest, q => q.ID, q => q.Parent_ID);

            if (result != null)
                return Json(result, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetListOfTables()
        {
            List<Model.DBLogs> lst = new List<Model.DBLogs>();
            Bussiness.DBLogsBL helper = new Bussiness.DBLogsBL();
            lst = helper.GetTables();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }


        public ActionResult ShowData(long ID)
        {
            Bussiness.DBLogsBL helper = new Bussiness.DBLogsBL();
            string html = helper.Select(ID).HtmlData;
            return Content(html);
        }

    }
}