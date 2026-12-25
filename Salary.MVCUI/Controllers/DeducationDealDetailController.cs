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
    public class DeducationDealDetailController : Controller
    {
        // GET: DeducationDealDetail
        public ActionResult Index(int DeducationDealID)
        {
            DeducationDealBL helper2 = new DeducationDealBL();
            DeducationDeal dd = helper2.Select(DeducationDealID);
            ViewData["dd"] = dd;


            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int DeducationDealID)
        {
            List<DeducationDealDetail> lst = new List<DeducationDealDetail>();
            DeducationDealDetailBL helper = new DeducationDealDetailBL();

            SalaryCalculationsDeductionDealsBL SCDD_BL = new SalaryCalculationsDeductionDealsBL();
            List<SalaryCalculationsDeductionDeals> lst_scdd = SCDD_BL.SelectByDeducationDealID(DeducationDealID);

            lst = helper.Select(DeducationDealID);
            for (int i = 0; i < lst.Count; i++)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(lst[i].Date), out jy, out jm, out jd);
                lst[i].Datestr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                int ID = lst[i].ID;
                DateTime PeymentDate;

                lst[i].PeymentStatus = lst_scdd.Any(q => q.DeducationDealDetailID == ID);
                if (lst[i].PeymentStatus)
                {
                    PeymentDate = lst_scdd.First(q => q.DeducationDealDetailID == ID).Date;
                    Hico.Common.DateConvert.GregorianToJalali(PeymentDate, out jy, out jm, out jd);
                    lst[i].PeymentDateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");
                }
                else
                {
                    lst[i].PeymentDateStr = "";
                }

            }
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2(int PersonnelID, int DeducationDealID)
        {
            List<DeducationDealDetail> lst = new List<DeducationDealDetail>();
            DeducationDealDetailBL helper = new DeducationDealDetailBL();

            lst = helper.Select(DeducationDealID);

            SalaryCalculationsDeductionDealsBL SalaryCalculationsDeductionDealsBL = new SalaryCalculationsDeductionDealsBL();
            List<SalaryCalculationsDeductionDeals> lst_scdd = SalaryCalculationsDeductionDealsBL.Select(PersonnelID);

            for (int i = 0; i < lst.Count; i++)
            {
                int ID = lst[i].ID;

                if (lst_scdd.Any(q => q.DeducationDealDetailID == ID))
                {
                    lst.Remove(lst[i]);
                }
            }


            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetPrice(int ID)
        {
            DeducationDealDetailBL helper = new DeducationDealDetailBL();
            return Content(helper.SelectByID(ID).Amount.ToString());
        }

        [HttpPost]
        public ActionResult Create(DeducationDealDetail entity, int DeducationDealID)
        {
            ModelState.Remove("Date");
            if (ModelState.IsValid)
            {
                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.Datestr);
                DeducationDealDetailBL helper = new DeducationDealDetailBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID(), DeducationDealID);
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(DeducationDealDetail entity)
        {
            ModelState.Remove("Date");
            if (ModelState.IsValid)
            {
                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.Datestr);
                DeducationDealDetailBL helper = new DeducationDealDetailBL();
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
        public ActionResult Destroy(DeducationDealDetail entity)
        {
            DeducationDealDetailBL helper = new DeducationDealDetailBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }

    }
}