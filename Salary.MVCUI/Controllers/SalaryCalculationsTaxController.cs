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
    public class SalaryCalculationsTaxController : Controller
    {
        // GET: SalaryCalculationsTax

        public JsonResult GetSalaryCalculationsTax(int Year, int Month, int PersonnelID)
        {
            Bussiness.SalaryCalculationsTaxBL helper = new Bussiness.SalaryCalculationsTaxBL();
            if (!helper.Exist(PersonnelID, Year, Month))
            {
                SalaryCalculationsTax entity = new SalaryCalculationsTax();
                entity.Month = Month;
                entity.Year = Year;
                entity.PersonnelID = PersonnelID;

                entity.Car = 0;
                entity.House = 0;
                entity.CashContinuousSalary = 0;
                entity.CashNonContinuousSalary = 0;

                entity.NonCashContinuousSalary = 0;
                entity.NonCashNonContinuousSalary = 0;

                entity.TotalTaxPrice = 0;

                helper.Insert(entity, UserLoginUtility.GetUserID());
            }
            Model.SalaryCalculationsTax s = helper.Select(PersonnelID, Year, Month);
            return Json(s);
        }

        public ActionResult Create(SalaryCalculationsTax entity)
        {
            SalaryCalculationsTaxBL helper = new SalaryCalculationsTaxBL();
            Messages.Response result = new Messages.Response();
            if (helper.Exist(entity.PersonnelID, entity.Year, entity.Month))
            {
                entity.ID = helper.Select(entity.PersonnelID, entity.Year, entity.Month).ID;
                result = helper.Update(entity, UserLoginUtility.GetUserID());
            }
            else
            {
                result = helper.Insert(entity, UserLoginUtility.GetUserID());
            }
            return MessageBox.Show2(result.Message, result.MessageType, "", true);
        }
    }
}