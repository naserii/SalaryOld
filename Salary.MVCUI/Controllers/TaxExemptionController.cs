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
    public class TaxExemptionController : Controller
    {
        // GET: TaxExemption
        public ActionResult Index()
        {
            return View();

        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<TaxExemption> lst = new List<TaxExemption>();
            TaxExemptionBL helper = new TaxExemptionBL();
            lst = helper.Select();

            for (int i = 0; i < lst.Count; i++)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(lst[i].Date), out jy, out jm, out jd);
                lst[i].Date = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
                lst[i].Datestr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(TaxExemption entity)
        {
            ModelState.Remove("Date");
            if (ModelState.IsValid)
            {
                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.Datestr);
                TaxExemptionBL helper = new TaxExemptionBL();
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

        public ActionResult Update(TaxExemption entity)
        {
            ModelState.Remove("Date");
            if (ModelState.IsValid)
            {
                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.Datestr);
                TaxExemptionBL helper = new TaxExemptionBL();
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
        public ActionResult Destroy(TaxExemption entity)
        {
            TaxExemptionBL helper = new TaxExemptionBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}