using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Salary.MVCUI
{
    public class StaticData
    {
        public enum FunctionalFactor_Type { Time = 1, Number = 2 };
        public enum LeaveSetting_Format { DayHourMinute = 1, HourMinute = 2 };

        /// <summary>
        /// موجودیت های سیستم
        /// </summary>
        public enum EntityType
        {
            [Description("محاسبه حقوق")]
            SalaryCalculation = 1,
            [Description("تسویه حساب")]
            Settlements = 2,
            [Description("تسویه کسورات توافقی")]
            SettlementsAccountingDeductionDeals = 3
        }
    }
}