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
    public class AccountingSettingsDeductionDealController : Controller
    {
        // GET: AccountingSettingsDeductionDeal
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<AccountingSettingsDeductionDeal> lst = new List<AccountingSettingsDeductionDeal>();
            AccountingSettingsDeductionDealBL helper = new AccountingSettingsDeductionDealBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<AccountingSettingsDeductionDeal> lst = new List<AccountingSettingsDeductionDeal>();
            AccountingSettingsDeductionDealBL helper = new AccountingSettingsDeductionDealBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(AccountingSettingsDeductionDeal entity)
        {
            if (entity.DeducationDealTypeID == 0)
                return MessageBox.Show("نوع کسورات را انتخاب کنید", MessageType.Error);

            if (entity.moeinID == 0)
                return MessageBox.Show("حساب معین را انتخاب کنید", MessageType.Error);


            if (ModelState.IsValid)
            {
                AccountingSettingsDeductionDealBL helper = new AccountingSettingsDeductionDealBL();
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
        public ActionResult Update(AccountingSettingsDeductionDeal entity)
        {
            if (entity.DeducationDealTypeID == 0)
                return MessageBox.Show("نوع کسورات را انتخاب کنید", MessageType.Error);

            if (entity.moeinID == 0)
                return MessageBox.Show("حساب معین را انتخاب کنید", MessageType.Error);


            if (ModelState.IsValid)
            {
                AccountingSettingsDeductionDealBL helper = new AccountingSettingsDeductionDealBL();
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
        public ActionResult Destroy(AccountingSettingsDeductionDeal entity)
        {
            AccountingSettingsDeductionDealBL helper = new AccountingSettingsDeductionDealBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType, "", true);

        }
    }
}