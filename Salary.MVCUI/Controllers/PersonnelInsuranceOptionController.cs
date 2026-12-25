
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
    public class PersonnelInsuranceOptionController : Controller
    {
        // GET: PersonnelInsuranceOption
        public ActionResult Index(int PersonnelOptionlID)
        {
            PersonnelOptionBL helper2 = new PersonnelOptionBL();
            PersonnelOption PO = helper2.Select(PersonnelOptionlID);
            ViewData["PO"] = PO;


            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelOptionlID)
        {
            List<PersonnelInsuranceOption> lst = new List<PersonnelInsuranceOption>();
            PersonnelInsuranceOptionBL helper = new PersonnelInsuranceOptionBL();
            lst = helper.Select(PersonnelOptionlID);
            for (int i = 0; i < lst.Count; i++)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(lst[i].EffectiveDate), out jy, out jm, out jd);
                lst[i].EffectiveDate = Convert.ToDateTime(jy.ToString() + "-" + jm.ToString() + "-" + jd.ToString());
                lst[i].EffectiveDatestr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(PersonnelInsuranceOption entity, int PersonnelOptionlID)
        {
            ModelState.Remove("EffectiveDate");
            if (ModelState.IsValid)
            {
                entity.EffectiveDate = Hico.Common.DateConvert.JalaliToGregorian(entity.EffectiveDatestr);
                PersonnelInsuranceOptionBL helper = new PersonnelInsuranceOptionBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID(), PersonnelOptionlID);
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }


        public ActionResult Update(PersonnelInsuranceOption entity)
        {
            ModelState.Remove("EffectiveDate");
            if (ModelState.IsValid)
            {
                entity.EffectiveDate = Hico.Common.DateConvert.JalaliToGregorian(entity.EffectiveDatestr);
                PersonnelInsuranceOptionBL helper = new PersonnelInsuranceOptionBL();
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
        public ActionResult Destroy(PersonnelInsuranceOption entity)
        {
            PersonnelInsuranceOptionBL helper = new PersonnelInsuranceOptionBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}