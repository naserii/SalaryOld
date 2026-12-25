using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class LeaveCalculationSettingsController : Controller
    {
        // GET: LeaveCalculationSettings
        public ActionResult Index()
        {

            Bussiness.HairTypeBL HairTypeBL = new Bussiness.HairTypeBL();
            ViewData["HairType"] = HairTypeBL.Select();

            Bussiness.LegalFactorBL LegalFactorBL = new Bussiness.LegalFactorBL();
            ViewData["LegalFactor"] = LegalFactorBL.Select();

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<Model.LeaveCalculationSettings> lst = new List<Model.LeaveCalculationSettings>();
            Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<Model.LeaveCalculationSettings> lst = new List<Model.LeaveCalculationSettings>();
            Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(int ID, string Date, int LegalFactorID, int HairTypeID, string Html, string Formula)
        {
            if (ID == 0)
            {
                //Insert
                Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();

                Model.LeaveCalculationSettings entity = new Model.LeaveCalculationSettings();
                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(Date);
                entity.LegalFactorID = LegalFactorID;
                entity.HairTypeID = HairTypeID;
                entity.Html = Html.UnReplaceHtmlEntities();
                entity.Formula = Formula.GetFormula(); 

                entity.CreateDate = DateTime.Now;
                entity.CreateUserID = UserLoginUtility.GetUserID();
                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserLoginUtility.GetUserID();

                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID());
                if (result.MessageType == Messages.MessageType.Success)
                    return MessageBox.Show2(result.Message, result.MessageType, "ResetForm(" + entity.ID + ");", true);
                else
                    return MessageBox.Show2(result.Message, result.MessageType, "", true);
            }
            else
            {
                //Update
                Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();
                Model.LeaveCalculationSettings entity = helper.Select(ID);

                entity.Date = Hico.Common.DateConvert.JalaliToGregorian(Date);
                entity.LegalFactorID = LegalFactorID;
                entity.HairTypeID = HairTypeID;
                entity.Html = Html.UnReplaceHtmlEntities();
                entity.Formula = Formula.GetFormula();

                entity.LastUpdateDate = DateTime.Now;
                entity.LastUpdateUserID = UserLoginUtility.GetUserID();

                Messages.Response result = new Messages.Response();
                result = helper.Update(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show2(result.Message, result.MessageType, "", true);
            }
        }

        public ActionResult Update(int? ID)
        {
            if (ID == null)
                RedirectToAction("Index");

            Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();
            Model.LeaveCalculationSettings entity = helper.Select((int)ID);

            int y, m, d;
            Hico.Common.DateConvert.GregorianToJalali(entity.Date, out y, out m, out d);
            entity.DateStr = y.ToString("0000") + "/" + m.ToString("00") + "/" + d.ToString("00");

            return View("Create", entity);
        }

        public ActionResult Destroy(int ID)
        {
            Bussiness.LeaveCalculationSettingsBL helper = new Bussiness.LeaveCalculationSettingsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }
    }
}