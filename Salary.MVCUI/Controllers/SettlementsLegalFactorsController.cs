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
    public class SettlementsLegalFactorsController : Controller
    {
        // GET: SettlementsLegalFactors

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest, int TypeID, int PersonnelID, int Year, int Month)
        {
            List<SettlementsLegalFactors> lst = new List<SettlementsLegalFactors>();
            Bussiness.SettlementsLegalFactorsBL helper = new Bussiness.SettlementsLegalFactorsBL();
            lst = helper.Select(TypeID, PersonnelID, Year, Month);
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create(SettlementsLegalFactors entity)
        {
            SettlementsLegalFactorsBL helper = new SettlementsLegalFactorsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Insert(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Update(SettlementsLegalFactors entity)
        {
            SettlementsLegalFactorsBL helper = new SettlementsLegalFactorsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Update(entity, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }

        public ActionResult Destroy(int ID)
        {
            SettlementsLegalFactorsBL helper = new SettlementsLegalFactorsBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID, UserLoginUtility.GetUserID());
            return MessageBox.Show2(result.Message, result.MessageType, "", true);

        }

        public ActionResult GetPrice(int LegalFactorID, int PersonnelID, int Year, int Month)
        {
            StaffingRulling sr = null;
            EmploymentSentence es = null;
            try
            {
                StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
                sr = StaffingRullingBL.SelectByPersonnelID(PersonnelID);

                EmploymentSentenceBL EmploymentSentenceBL = new EmploymentSentenceBL();
                es = EmploymentSentenceBL.Select(LegalFactorID, sr.HairTypeID);
            }
            catch (Exception ex)
            {
                return Content("-1");
            }

            if (es.NatureID == 2) //محاسباتی
            {
                long Price = 0;
                SettlementsBL SettlementsBL = new SettlementsBL();
                bool IsFirst;
                Settlements LastSettlement = SettlementsBL.SelectLast(PersonnelID, out IsFirst);

                if (LastSettlement == null && IsFirst || (Year == LastSettlement.Year && Month == LastSettlement.Month && LastSettlement.PersonnelID == PersonnelID))
                {
                    string Code = Calculator.RenderCode(Year, Month, PersonnelID, es.Formula);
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

                        Code = Calculator.RenderCode(Year, Month, PersonnelID, es.Formula);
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

                return Content("2;" + Price.ToString());
            }
            else //ازاد
            {
                return Content("1;0");
            }

        }

    }
}