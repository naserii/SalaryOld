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
    public class AccountingSettingsLegalFactorController : Controller
    {
        // GET: AccountingSettingsLegalFactor
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<AccountingSettingsLegalFactor> lst = new List<AccountingSettingsLegalFactor>();
            AccountingSettingsLegalFactorBL helper = new AccountingSettingsLegalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<AccountingSettingsLegalFactor> lst = new List<AccountingSettingsLegalFactor>();
            AccountingSettingsLegalFactorBL helper = new AccountingSettingsLegalFactorBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(AccountingSettingsLegalFactor entity)
        {
            if(entity.LegalFactorID == 0)
                return MessageBox.Show("عامل حقوقی را انتخاب کنید", MessageType.Error);

            if (entity.moeinID == 0)
                return MessageBox.Show("حساب معین را انتخاب کنید", MessageType.Error);


            if (ModelState.IsValid)
            {
                AccountingSettingsLegalFactorBL helper = new AccountingSettingsLegalFactorBL();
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
        public ActionResult Update(AccountingSettingsLegalFactor entity)
        {
            if (entity.LegalFactorID == 0)
                return MessageBox.Show("عامل حقوقی را انتخاب کنید", MessageType.Error);

            if (entity.moeinID == 0)
                return MessageBox.Show("حساب معین را انتخاب کنید", MessageType.Error);

            if (ModelState.IsValid)
            {
                AccountingSettingsLegalFactorBL helper = new AccountingSettingsLegalFactorBL();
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
        public ActionResult Destroy(AccountingSettingsLegalFactor entity)
        {
            AccountingSettingsLegalFactorBL helper = new AccountingSettingsLegalFactorBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);

        }
    }
}