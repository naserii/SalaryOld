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
    public class TaxExemptionDetailController : Controller
    {
        // GET: TaxExemptionDetail
        public ActionResult Index(int TaxExemptionID)
        {
            TaxExemptionBL helper2 = new TaxExemptionBL();
            TaxExemption tx = helper2.Select(TaxExemptionID);
            ViewData["tx"] = tx;


            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int TaxExemptionID)
        {
            List<TaxExemptionDetail> lst = new List<TaxExemptionDetail>();
            TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
            lst = helper.Select(TaxExemptionID);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(TaxExemptionDetail entity, int TaxExemptionID)
        {

            if (ModelState.IsValid)
            {
                TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID(), TaxExemptionID);
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(TaxExemptionDetail entity)
        {
            if (ModelState.IsValid)
            {
                TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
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
        public ActionResult Destroy(TaxExemptionDetail entity)
        {
            TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }

        public ActionResult CheckHaveFirst(int TaxExemptionID)
        {
            List<TaxExemptionDetail> lst = new List<TaxExemptionDetail>();
            TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
            lst = helper.Select(TaxExemptionID).Where(q => q.IsFirst == true).ToList();
            if (lst.Count > 0)
            {

                int LastID = helper.Select(TaxExemptionID).Max(q => q.ID);
                TaxExemptionDetail tx = new TaxExemptionDetail();
                tx = helper.Select(TaxExemptionID).First(q => q.ID == LastID);
                return Content((tx.SalariesTo + 1).ToString());
            }

            else
                return Content("0");
        }

        public ActionResult GetFirst(int TaxExemptionID)
        {
            TaxExemptionDetail tx = new TaxExemptionDetail();
            TaxExemptionDetailBL helper = new TaxExemptionDetailBL();
            tx = helper.Select(TaxExemptionID).First(q => q.IsFirst == true);
            if (tx != null)
            {
                return Content((tx.AnnualSalary).ToString());
            }

            else
                return Content("0");
        }
    }
}