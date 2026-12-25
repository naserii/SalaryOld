using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Salary.Bussiness;
using Salary.Model;
using Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class AccountingSettingsController : Controller
    {
        // GET: AccountingSettings
        public ActionResult Index()
        {
            AccountingSettingsBL helper = new AccountingSettingsBL();
            AccountingSettings entity = helper.Select();

            Salary.MVCUI.AccountingServiceClient.AccountingServiceClient client = new Salary.MVCUI.AccountingServiceClient.AccountingServiceClient();
            AccountingServiceClient.LedgerRespone response = new AccountingServiceClient.LedgerRespone();
            response = client.LedgerGetTotalInfo();
            ViewData["Moeins"] = response.ledgerInfoList.Select(q => new TypeManagement() { ID = q.L_ID, RelatedTable = "", Title = q.L_AccountTitle, Value = q.L_ID }).ToList();

            LegalFactorBL helper1 = new LegalFactorBL();
            ViewData["LegalFactor"] = helper1.Select().Select(q => new TypeManagement() { ID = q.ID , RelatedTable = "" , Title = q.Title , Value = q.ID }).ToList();

            DeducationDealTypeBL helper2 = new DeducationDealTypeBL();
            ViewData["DeducationDealType"] = helper2.Select().Select(q => new TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Title, Value = q.ID }).ToList();

            return View(entity);
        }


        public ActionResult Update(AccountingSettings entity)
        {
            if (ModelState.IsValid)
            {
                AccountingSettingsBL helper = new AccountingSettingsBL();
                Messages.Response result = new Messages.Response();
                result = helper.Update(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show2(result.Message, result.MessageType, "", true);
            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show2(ModelState.GetErrors(), MessageType.Error, "", true);
            }
        }
    }
}