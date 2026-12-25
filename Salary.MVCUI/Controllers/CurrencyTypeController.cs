using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Common.ServiceLayer;
using Common.ServiceLayer.ViewModels;
using Messages;

namespace Salary.MVCUI.Controllers
{
    public class CurrencyTypeController : Controller
    {
        // GET: CurrencyType
        public ActionResult GetList2()
        {
            List<CurrencyTypeViewModel> lst = new List<CurrencyTypeViewModel>();
            CurrencyTypeWebAPIHelper helper = new CurrencyTypeWebAPIHelper();
            lst = helper.Select().Where(q => q.Active == true).ToList();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }
    }
}