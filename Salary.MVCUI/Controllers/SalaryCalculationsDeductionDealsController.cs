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
    public class SalaryCalculationsDeductionDealsController : Controller
    {
        // GET: SalaryCalculationsDeductionDeals
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelID, int Year, int Month)
        {
            List<SalaryCalculationsDeductionDeals> lst = new List<SalaryCalculationsDeductionDeals>();
            SalaryCalculationsDeductionDealsBL helper = new SalaryCalculationsDeductionDealsBL();
            
            lst = helper.Select(PersonnelID, Year, Month);

            DeducationDealBL DeducationDealBL = new DeducationDealBL();
            List<DeducationDeal> lst_dd = DeducationDealBL.SelectByPersonnelID(PersonnelID);

            DeducationDealDetailBL DeducationDealDetailBL = new DeducationDealDetailBL();
            List<DeducationDealDetail> lst_ddd = DeducationDealDetailBL.Select();

            DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
            List<DeducationDealType> lst_types = DeducationDealTypeBL.Select();


            foreach (var item in lst)
            {
                int jy, jm, jd;

                Hico.Common.DateConvert.GregorianToJalali(Convert.ToDateTime(item.Date), out jy, out jm, out jd);
                item.DateStr = jy.ToString() + "/" + jm.ToString("00") + "/" + jd.ToString("00");

                item.Number = lst_ddd.First(q => q.ID == item.DeducationDealDetailID).InstallmentNumber.ToString();

                int typeID = lst_dd.First(q => q.ID == item.DeducationDealID).DeducationDealTypelID;
                item.TypeName = lst_types.First(q => q.ID == typeID).Title;

            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(SalaryCalculationsDeductionDeals entity)
        {
            SalaryCalculationsDeductionDealsBL helper = new SalaryCalculationsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.DateStr);
            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(SalaryCalculationsDeductionDeals entity)
        {
            SalaryCalculationsDeductionDealsBL helper = new SalaryCalculationsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            entity.Date = Hico.Common.DateConvert.JalaliToGregorian(entity.DateStr);
            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            SalaryCalculationsDeductionDealsBL helper = new SalaryCalculationsDeductionDealsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }
    }
}