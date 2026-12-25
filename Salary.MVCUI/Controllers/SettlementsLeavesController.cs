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
    public class SettlementsLeavesController : Controller
    {
        // GET: SettlementsLeaves
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int PersonnelID, int Year, int Month)
        {
            List<SettlementsLeaves> lst = new List<SettlementsLeaves>();
            Bussiness.SettlementsLeavesBL helper = new Bussiness.SettlementsLeavesBL();
            lst = helper.Select(PersonnelID, Year, Month);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(SettlementsLeaves entity)
        {
            SettlementsLeavesBL helper = new SettlementsLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(SettlementsLeaves entity)
        {
            SettlementsLeavesBL helper = new SettlementsLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            SettlementsLeavesBL helper = new SettlementsLeavesBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);

        }

        public ActionResult GetPrice(int LegalFactorID, int PersonnelID, int Year, int Month)
        {
            StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
            StaffingRulling sr = StaffingRullingBL.SelectByPersonnelID(PersonnelID);

            LeaveCalculationSettingsBL LeaveCalculationSettingsBL = new LeaveCalculationSettingsBL();
            LeaveCalculationSettings lcs = LeaveCalculationSettingsBL.Select(LegalFactorID, sr.HairTypeID);

            long Price = 0;
            SettlementsBL SettlementsBL = new SettlementsBL();
            bool IsFirst;
            Settlements LastSettlement = SettlementsBL.SelectLast(PersonnelID, out IsFirst);

            if (LastSettlement == null && IsFirst || (Year == LastSettlement.Year && Month == LastSettlement.Month && LastSettlement.PersonnelID == PersonnelID))
            {
                string Code = Calculator.RenderCode(Year, Month, PersonnelID, lcs.Formula);
                Price = Calculator.Calculate(Code);
            }
            else
            {
                //Loop For Others
                string Code = "";
                Price = 0;
                bool Loop = true;
                while (Loop)
                {
                    int y = LastSettlement.Year;
                    int m = LastSettlement.Month + 1;

                    Code = Calculator.RenderCode(Year, Month, PersonnelID, lcs.Formula);
                    Price += Calculator.Calculate(Code);

                    m++;
                    if (m == 13)
                    {
                        m = 1;
                        y++;
                    }

                    if (m > Month)
                    {
                        if (y == Year)
                        {
                            Loop = false;
                            break;
                        }
                    }

                    if (y > Year)
                    {
                        Loop = false;
                        break;
                    }
                }
            }

            return Content(Price.ToString());


        }
    }
}