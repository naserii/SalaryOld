using Base.ServiceLayer;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class SettlementsDeductionDealsController : Controller
    {
        // GET: SettlementsDeductionDeals
        // GET: SettlementsAccountingDeductionDeals
        public ActionResult Index()
        {
            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelID, int Year, int Month)
        {
            List<SettlementsDeductionDeals> lst = new List<SettlementsDeductionDeals>();
            Bussiness.SettlementsDeductionDealsBL helper = new Bussiness.SettlementsDeductionDealsBL();
            lst = helper.Select(PersonnelID, Year, Month);

            DeducationDealBL DeducationDealBL = new DeducationDealBL();
            List<DeducationDeal> lst_dd = DeducationDealBL.SelectByPersonnelID(PersonnelID);

            DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
            List<DeducationDealType> lst_types = DeducationDealTypeBL.Select();

            foreach (var item in lst)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(item.Date), out jy, out jm, out jd);
                item.DateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                int typeID = lst_dd.First(q => q.ID == item.DeducationDealID).DeducationDealTypelID;
                item.TypeName = lst_types.First(q => q.ID == typeID).Title;

            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(SettlementsDeductionDeals entity)
        {
            SettlementsDeductionDealsBL helper = new SettlementsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.DateStr);
            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(SettlementsDeductionDeals entity)
        {
            SettlementsDeductionDealsBL helper = new SettlementsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.DateStr);
            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            SettlementsDeductionDealsBL helper = new SettlementsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);

        }

        public ActionResult GetPrice(int PersonnelID, int? ID)
        {
            long sum = 0;
            try
            {
                if (ID != null)
                {
                    SalaryCalculationsDeductionDealsBL scdd_BL = new SalaryCalculationsDeductionDealsBL();
                    List<SalaryCalculationsDeductionDeals> lst = scdd_BL.Select(PersonnelID);
                    sum = lst.Where(q => q.DeducationDealID == ID).Sum(q => q.Price);
                }
                return Content(sum.ToString());
            }
            catch (Exception ex)
            {
                sum = 0;
                return Content(sum.ToString());
            }
        }

    }
}