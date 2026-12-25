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
    public class SalaryCalculationsInsuranceController : Controller
    {
        // GET: SalaryCalculationsInsurance
        public JsonResult GetSalaryCalculationsInsurance(int Year, int Month, int PersonnelID)
        {
            InsuranceCalculationSettingsBL InsuranceCalculationSettingsBL = new InsuranceCalculationSettingsBL();

            PersonnelOptionBL PersonnelOptionBL = new PersonnelOptionBL();
            PersonnelOption PersonnelOption = PersonnelOptionBL.SelectByPersonnelID(PersonnelID);

            PersonnelInsuranceOptionBL PersonnelInsuranceOptionBL = new PersonnelInsuranceOptionBL();
            PersonnelInsuranceOption PersonnelInsuranceOption = PersonnelInsuranceOptionBL.SelectLast(PersonnelOption.ID);

            SalaryCalculationsInsuranceBL helper = new SalaryCalculationsInsuranceBL();

            if (!helper.Exist(PersonnelID, Year, Month))
            {
                SalaryCalculationsInsurance entity = new SalaryCalculationsInsurance();
                entity.Month = Month;
                entity.Year = Year;
                entity.PersonnelID = PersonnelID;

                if (PersonnelOption.IsInsuranceable) //بیمه پذیر
                {
                    entity.SalaryCoveredByInsurance = InsuranceCalculationSettingsBL.Calculate(Year, Month, PersonnelID);

                    entity.CarUsagePrice = 0;
                    if (PersonnelOption.UseCar == 1) //با راننده
                    {
                        entity.CarUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.1);
                    }
                    else if (PersonnelOption.UseCar == 2)//بدون راننده
                    {
                        entity.CarUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.05);
                    }

                    entity.HouseUsagePrice = 0;
                    if (PersonnelOption.Housing == 1) //با اثاثه
                    {
                        entity.HouseUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.25);
                    }
                    else if (PersonnelOption.Housing == 2)//بدون اثاثه
                    {
                        entity.HouseUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.20);
                    }

                    entity.TotalPriceCoveredByInsurance = entity.SalaryCoveredByInsurance + entity.CarUsagePrice + entity.HouseUsagePrice;

                    entity.PersonnelShareInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.PersonnelInsuranceCont, 100)));
                    entity.EmployerShareInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.EmployerInsuranceCont, 100)));
                    entity.UnemploymentInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.UnemploymentInsuranceCont, 100)));
                }
                else
                {
                    entity.SalaryCoveredByInsurance = 0;
                    entity.CarUsagePrice = 0;
                    entity.HouseUsagePrice = 0;

                    entity.TotalPriceCoveredByInsurance = 0;

                    entity.PersonnelShareInsurancePrice = 0;
                    entity.EmployerShareInsurancePrice = 0;

                    entity.UnemploymentInsurancePrice = 0;
                }

                helper.Insert(entity, UserLoginUtility.GetUserID());
            }
            else
            {
                SalaryCalculationsInsurance entity = new SalaryCalculationsInsurance();
                entity.Month = Month;
                entity.Year = Year;
                entity.PersonnelID = PersonnelID;

                if (PersonnelOption.IsInsuranceable) //بیمه پذیر
                {
                    entity.SalaryCoveredByInsurance = InsuranceCalculationSettingsBL.Calculate(Year, Month, PersonnelID);

                    entity.CarUsagePrice = 0;
                    if (PersonnelOption.UseCar == 1) //با راننده
                    {
                        entity.CarUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.1);
                    }
                    else if (PersonnelOption.UseCar == 2)//بدون راننده
                    {
                        entity.CarUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.05);
                    }

                    entity.HouseUsagePrice = 0;
                    if (PersonnelOption.Housing == 1) //با اثاثه
                    {
                        entity.HouseUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.25);
                    }
                    else if (PersonnelOption.Housing == 2)//بدون اثاثه
                    {
                        entity.HouseUsagePrice = (long)(entity.SalaryCoveredByInsurance * 0.20);
                    }

                    entity.TotalPriceCoveredByInsurance = entity.SalaryCoveredByInsurance + entity.CarUsagePrice + entity.HouseUsagePrice;

                    entity.PersonnelShareInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.PersonnelInsuranceCont, 100)));
                    entity.EmployerShareInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.EmployerInsuranceCont, 100)));
                    entity.UnemploymentInsurancePrice = (long)(entity.SalaryCoveredByInsurance * (decimal.Divide(PersonnelInsuranceOption.UnemploymentInsuranceCont, 100)));
                }
                else
                {
                    entity.SalaryCoveredByInsurance = 0;
                    entity.CarUsagePrice = 0;
                    entity.HouseUsagePrice = 0;

                    entity.TotalPriceCoveredByInsurance = 0;

                    entity.PersonnelShareInsurancePrice = 0;
                    entity.EmployerShareInsurancePrice = 0;

                    entity.UnemploymentInsurancePrice = 0;
                }

                entity.ID = helper.Select(entity.PersonnelID, entity.Year, entity.Month).ID;
                helper.Update(entity, UserLoginUtility.GetUserID());
            }

            Model.SalaryCalculationsInsurance s = helper.Select(PersonnelID, Year, Month);
            return Json(s);
        }
    }
}