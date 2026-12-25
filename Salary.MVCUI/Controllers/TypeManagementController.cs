using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class TypeManagementController : Controller
    {
        // GET: TypeManagement
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetList(string RelatedTable)
        {
            List<TypeManagement> lst = new List<TypeManagement>();
            TypeManagementBL helper = new TypeManagementBL();
            lst = helper.Select(RelatedTable);
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }
    }
}