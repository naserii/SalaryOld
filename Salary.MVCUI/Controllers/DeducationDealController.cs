using Base.ServiceLayer;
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
    public class DeducationDealController : Controller
    {
        // GET: DeducationDeal
        public ActionResult Index()
        {

            NaturalPersonWebAPIHelper NPPerson = new NaturalPersonWebAPIHelper();
            ViewData["Personnel"] = NPPerson.Select().Where(q => q.IsPersonnel == true).ToList().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();

            DeducationDealTypeBL type = new DeducationDealTypeBL();
            ViewData["DeducationDealType"] = type.Select();

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<DeducationDeal> lst = new List<DeducationDeal>();
            DeducationDealBL helper = new DeducationDealBL();
            lst = helper.Select();

            SalaryCalculationsDeductionDealsBL SCDD_BL = new SalaryCalculationsDeductionDealsBL();

            for (int i = 0; i < lst.Count; i++)
            {
                List<SalaryCalculationsDeductionDeals> lst_scdd = SCDD_BL.SelectByDeducationDealID(lst[i].ID);
                lst[i].NumberOfPaidInstallments = lst_scdd.Count();
                lst[i].NumberOfNotPaidInstallments = lst[i].NumberOfInstallments - lst[i].NumberOfPaidInstallments;
            }

            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2(int PersonnelID)
        {
            List<DeducationDeal> lst = new List<DeducationDeal>();
            DeducationDealBL helper = new DeducationDealBL();
            lst = helper.SelectByPersonnelID(PersonnelID);

            DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
            List<DeducationDealType> lst_types = DeducationDealTypeBL.Select();

            List<TypeManagement> res = lst.Select(q => new TypeManagement()
            { ID = q.ID, RelatedTable = "", Title = lst_types.First(x => x.ID == q.DeducationDealTypelID).Title, Value = q.ID }).ToList();

            if (res != null)
                return Json(res, JsonRequestBehavior.AllowGet);
            else
                return null;
        }


        [HttpPost]
        public ActionResult Create(DeducationDeal entity)
        {

            if (ModelState.IsValid)
            {
                DeducationDealBL helper = new DeducationDealBL();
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

        public ActionResult Update(DeducationDeal entity)
        {
            if (ModelState.IsValid)
            {
                DeducationDealBL helper = new DeducationDealBL();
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
        public ActionResult Destroy(DeducationDeal entity)
        {
            DeducationDealBL helper = new DeducationDealBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }
    }
}