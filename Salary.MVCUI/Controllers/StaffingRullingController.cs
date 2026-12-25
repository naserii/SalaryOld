using Base.ServiceLayer;
using Common.ServiceLayer;
using Common.ServiceLayer.ViewModels;
using Base.ServiceLayer.ViewModels;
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
    public class StaffingRullingController : Controller
    {
        // GET: StaffingRulling
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.Select().Where(q => q.IsPersonnel == true).ToList().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();

            CostCenterWebAPIHelper cc = new CostCenterWebAPIHelper();
            ViewData["costcenter"] = cc.Select();

            HairTypeBL hair = new HairTypeBL();
            ViewData["HairType"] = hair.Select();

            JobsTypeBL job = new JobsTypeBL();
            ViewData["JobsType"] = job.Select();


            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<StaffingRulling> lst = new List<StaffingRulling>();
            StaffingRullingBL helper = new StaffingRullingBL();
            lst = helper.Select();
            for (int i = 0; i < lst.Count; i++)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(lst[i].EffectiveDate), out jy, out jm, out jd);
                lst[i].EffectiveDate = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
                lst[i].EffectiveDatestr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(lst[i].RegisterDate), out jy, out jm, out jd);
                lst[i].RegisterDate = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
                lst[i].RegisterDatestr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }
        public ActionResult GetListCostCenter()
        {
            List<CostCenterViewModel> lst = new List<CostCenterViewModel>();
            CostCenterWebAPIHelper helper = new CostCenterWebAPIHelper();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(StaffingRulling entity)
        {
            ModelState.Remove("EffectiveDate");
            ModelState.Remove("RegisterDate");
            if (ModelState.IsValid)
            {
                entity.EffectiveDate = Hico.Common.DateConvert.JalaliToGregorian(entity.EffectiveDatestr);
                entity.RegisterDate = Hico.Common.DateConvert.JalaliToGregorian(entity.RegisterDatestr);
                StaffingRullingBL helper = new StaffingRullingBL();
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

        public ActionResult Update(StaffingRulling entity)
        {

            ModelState.Remove("EffectiveDate");
            ModelState.Remove("RegisterDate");
            if (ModelState.IsValid)
            {

                entity.EffectiveDate = Hico.Common.DateConvert.JalaliToGregorian(entity.EffectiveDatestr);
                entity.RegisterDate = Hico.Common.DateConvert.JalaliToGregorian(entity.RegisterDatestr);
                StaffingRullingBL helper = new StaffingRullingBL();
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
        public ActionResult Destroy(StaffingRulling entity)
        {
            StaffingRullingBL helper = new StaffingRullingBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}