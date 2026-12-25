using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class SecurityObjectsController : Controller
    {
        // GET: SecurityObjects
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {

            List<Model.SecurityObjects> lst = new List<Model.SecurityObjects>();
            Bussiness.SecurityObjectsBL helper = new Bussiness.SecurityObjectsBL();
            lst = helper.Select();
            var result = lst.ToTreeDataSourceResult(dsRequest, q => q.ID, q => q.Parent_ID);

            if (result != null)
                return Json(result, JsonRequestBehavior.AllowGet);
            else
                return null;

        }


    }
}