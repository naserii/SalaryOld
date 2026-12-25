namespace Salary.Model.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Salary.Model.Context>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(Salary.Model.Context context)
        {
            #region Insert MainData

            context.TypeManagement.RemoveRange(context.TypeManagement.ToList());
            context.SaveChanges();

            if (context.TypeManagement.Count() < 20)
            {
                List<TypeManagement> types = new List<TypeManagement>();


                types.Add(new TypeManagement() { ID = 1, RelatedTable = "PersonnelOption", Title = "استفاده از مسکن سازمان با اثاثه", Value = 1 });
                types.Add(new TypeManagement() { ID = 2, RelatedTable = "PersonnelOption", Title = "استفاده از مسکن سازمان بدون اثاثه", Value = 2 });

                types.Add(new TypeManagement() { ID = 3, RelatedTable = "PersonnelOption1", Title = "استفاده از خودرو سازمان با راننده", Value = 1 });
                types.Add(new TypeManagement() { ID = 4, RelatedTable = "PersonnelOption1", Title = "استفاده از خودرو سازمان بدون راننده", Value = 2 });

                types.Add(new TypeManagement() { ID = 5, RelatedTable = "LegalFactor", Title = "مزايا", Value = 1 });
                types.Add(new TypeManagement() { ID = 6, RelatedTable = "LegalFactor", Title = "كسورات", Value = 2 });

                types.Add(new TypeManagement() { ID = 7, RelatedTable = "LegalFactor1", Title = "مستمر", Value = 1 });
                types.Add(new TypeManagement() { ID = 8, RelatedTable = "LegalFactor1", Title = "غيرمستمر", Value = 2 });

                types.Add(new TypeManagement() { ID = 9, RelatedTable = "LegalFactor2", Title = "نقدی", Value = 1 });
                types.Add(new TypeManagement() { ID = 10, RelatedTable = "LegalFactor2", Title = "غيرنقدی", Value = 2 });

                types.Add(new TypeManagement() { ID = 11, RelatedTable = "LegalFactor3", Title = "ماهيانه", Value = 1 });
                types.Add(new TypeManagement() { ID = 12, RelatedTable = "LegalFactor3", Title = "عيدی", Value = 2 });
                types.Add(new TypeManagement() { ID = 13, RelatedTable = "LegalFactor3", Title = "سنوات", Value = 3 });
                types.Add(new TypeManagement() { ID = 14, RelatedTable = "LegalFactor3", Title = "مرخصی", Value = 4 });

                types.Add(new TypeManagement() { ID = 15, RelatedTable = "EmploymentSentence", Title = "آزاد", Value = 1 });
                types.Add(new TypeManagement() { ID = 16, RelatedTable = "EmploymentSentence", Title = "محاسباتی", Value = 2 });

                types.Add(new TypeManagement() { ID = 17, RelatedTable = "LeaveSetting", Title = "روز-ساعت-دقیقه", Value = 1 });
                types.Add(new TypeManagement() { ID = 18, RelatedTable = "LeaveSetting", Title = "ساعت-دقیقه", Value = 2 });

                types.Add(new TypeManagement() { ID = 19, RelatedTable = "FunctionalFactor", Title = "زمان", Value = 1 });
                types.Add(new TypeManagement() { ID = 20, RelatedTable = "FunctionalFactor", Title = "عدد", Value = 2 });

                context.TypeManagement.AddRange(types);
                context.SaveChanges();
            }

            if (context.PaymentOption.Count() < 1)
            {
                PaymentOption py = new PaymentOption();
                py.OverPaymentTtile = "تست";
                py.PayDeducationTitle = "تست";
                py.CreateDate = DateTime.Now;
                py.LastUpdateDate = DateTime.Now;

                context.PaymentOption.Add(py);
                context.SaveChanges();
            }

            if (context.LeaveSetting.Count() < 1)
            {
                LeaveSetting lv = new LeaveSetting();
                lv.Format = 1;

                lv.EachDayEquivalent = 24;
                lv.ToAccumulate = true;
                lv.UseMore = true;

                lv.LastUpdateDate = DateTime.Now;

                context.LeaveSetting.Add(lv);
                context.SaveChanges();
            }

            if (context.AccountingSettings.Count() < 1)
            {
                AccountingSettings acc = new AccountingSettings();

                acc.EmployerInsuranceContribution_CostAccount_moeinID = 0;
                acc.PersonnelInsuranceContribution_PayableAccount_moeinID = 0;
                acc.PersonnelRights_PayableAccount_moeinID = 0;
                acc.RoundingRights_CostAccount_moeinID = 0;
                acc.TaxOnWages_PayableAccount_moeinID = 0;
                acc.UnemploymentInsurance_CostAccount_moeinID = 0;
                acc.UnemploymentInsurance_PayableAccount_moeinID = 0;

                context.AccountingSettings.Add(acc);
                context.SaveChanges();
            }


            if (context.SecurityObjects.Count() < 77)
            {
                context.SecurityObjects.RemoveRange(context.SecurityObjects.ToList());
                context.SaveChanges();

                List<SecurityObjects> objects = new List<SecurityObjects>();

                //PaymentOption
                objects.Add(new SecurityObjects() { ID = 10, Parent_ID = null, Controller = "PaymentOption", Action = "Index", Title = "تنظیمات پرداخت", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });

                //JobsType
                objects.Add(new SecurityObjects() { ID = 11, Parent_ID = null, Controller = "JobsType", Action = "Index", Title = "انواع شغل", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1101, Parent_ID = 11, Controller = "JobsType", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1102, Parent_ID = 11, Controller = "JobsType", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1103, Parent_ID = 11, Controller = "JobsType", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //LegalFactor
                objects.Add(new SecurityObjects() { ID = 12, Parent_ID = null, Controller = "LegalFactor", Action = "Index", Title = "عوامل حقوقی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1201, Parent_ID = 12, Controller = "LegalFactor", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1202, Parent_ID = 12, Controller = "LegalFactor", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1203, Parent_ID = 12, Controller = "LegalFactor", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //RulingFactor
                objects.Add(new SecurityObjects() { ID = 13, Parent_ID = null, Controller = "RulingFactor", Action = "Index", Title = "عوامل حکمی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1301, Parent_ID = 13, Controller = "RulingFactor", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1302, Parent_ID = 13, Controller = "RulingFactor", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1303, Parent_ID = 13, Controller = "RulingFactor", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //FunctionalFactor
                objects.Add(new SecurityObjects() { ID = 14, Parent_ID = null, Controller = "FunctionalFactor", Action = "Index", Title = "عوامل کارکردی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1401, Parent_ID = 14, Controller = "FunctionalFactor", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1402, Parent_ID = 14, Controller = "FunctionalFactor", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1403, Parent_ID = 14, Controller = "FunctionalFactor", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //HairType
                objects.Add(new SecurityObjects() { ID = 15, Parent_ID = null, Controller = "HairType", Action = "Index", Title = "انواع استخدام", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1501, Parent_ID = 15, Controller = "HairType", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1502, Parent_ID = 15, Controller = "HairType", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1503, Parent_ID = 15, Controller = "HairType", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //DeducationDealType
                objects.Add(new SecurityObjects() { ID = 16, Parent_ID = null, Controller = "DeducationDealType", Action = "Index", Title = "انواع کسورات توافقی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1601, Parent_ID = 16, Controller = "DeducationDealType", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1602, Parent_ID = 16, Controller = "DeducationDealType", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1603, Parent_ID = 16, Controller = "DeducationDealType", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //LeaveSetting
                objects.Add(new SecurityObjects() { ID = 17, Parent_ID = null, Controller = "LeaveSetting", Action = "Index", Title = "تنظیمات مرخصی پرسنل", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });

                //EmploymentSentence
                objects.Add(new SecurityObjects() { ID = 18, Parent_ID = null, Controller = "EmploymentSentence", Action = "Index", Title = "حکم استخدامی پرسنل", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1801, Parent_ID = 18, Controller = "EmploymentSentence", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1802, Parent_ID = 18, Controller = "EmploymentSentence", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1803, Parent_ID = 18, Controller = "EmploymentSentence", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //LeaveCalculationSettings
                objects.Add(new SecurityObjects() { ID = 19, Parent_ID = null, Controller = "LeaveCalculationSettings", Action = "Index", Title = "تنظیمات بازخرید مرخصی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 1901, Parent_ID = 19, Controller = "LeaveCalculationSettings", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1902, Parent_ID = 19, Controller = "LeaveCalculationSettings", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 1903, Parent_ID = 19, Controller = "LeaveCalculationSettings", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //InsuranceCalculationSettings
                objects.Add(new SecurityObjects() { ID = 20, Parent_ID = null, Controller = "InsuranceCalculationSettings", Action = "Index", Title = "تنظیمات محاسبه بیمه", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2001, Parent_ID = 20, Controller = "InsuranceCalculationSettings", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2002, Parent_ID = 20, Controller = "InsuranceCalculationSettings", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2003, Parent_ID = 20, Controller = "InsuranceCalculationSettings", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //TaxExemption
                objects.Add(new SecurityObjects() { ID = 21, Parent_ID = null, Controller = "TaxExemption", Action = "Index", Title = "معافیت های مالیاتی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2101, Parent_ID = 21, Controller = "TaxExemption", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2102, Parent_ID = 21, Controller = "TaxExemption", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2103, Parent_ID = 21, Controller = "TaxExemption", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //TaxExemptionDetail
                objects.Add(new SecurityObjects() { ID = 2104, Parent_ID = 21, Controller = "TaxExemptionDetail", Action = "Index", Title = "جزئیات معافیت های مالیاتی", System = "Salary", Section = "تعاریف سازمانی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 210401, Parent_ID = 2104, Controller = "TaxExemptionDetail", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 210402, Parent_ID = 2104, Controller = "TaxExemptionDetail", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 210403, Parent_ID = 2104, Controller = "TaxExemptionDetail", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف سازمانی", Type = "Button" });

                //User
                objects.Add(new SecurityObjects() { ID = 22, Parent_ID = null, Controller = "User", Action = "Index", Title = "لیست کاربران", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });

                //UserActivities
                objects.Add(new SecurityObjects() { ID = 23, Parent_ID = null, Controller = "UserActivities", Action = "Index", Title = "سوابق کاربران", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });

                //Personnels
                objects.Add(new SecurityObjects() { ID = 24, Parent_ID = null, Controller = "Personnels", Action = "Index", Title = "لیست پرسنل", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });

                //PersonnelOption
                objects.Add(new SecurityObjects() { ID = 25, Parent_ID = null, Controller = "PersonnelOption", Action = "Index", Title = "تنظیمات پرسنلی", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2501, Parent_ID = 25, Controller = "PersonnelOption", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2502, Parent_ID = 25, Controller = "PersonnelOption", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2503, Parent_ID = 25, Controller = "PersonnelOption", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //PersonnelInsuranceOption
                objects.Add(new SecurityObjects() { ID = 2504, Parent_ID = 25, Controller = "PersonnelInsuranceOption", Action = "Index", Title = "تنظیمات پرسنل بیمه پذیر", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 250401, Parent_ID = 2504, Controller = "PersonnelInsuranceOption", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 250402, Parent_ID = 2504, Controller = "PersonnelInsuranceOption", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 250403, Parent_ID = 2504, Controller = "PersonnelInsuranceOption", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //DeducationDeal
                objects.Add(new SecurityObjects() { ID = 26, Parent_ID = null, Controller = "DeducationDeal", Action = "Index", Title = "کسورات توافقی", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2601, Parent_ID = 26, Controller = "DeducationDeal", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2602, Parent_ID = 26, Controller = "DeducationDeal", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2603, Parent_ID = 26, Controller = "DeducationDeal", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //DeducationDealDetail
                objects.Add(new SecurityObjects() { ID = 2604, Parent_ID = 26, Controller = "DeducationDealDetail", Action = "Index", Title = "جزئیات کسورات توافقی", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 260401, Parent_ID = 2604, Controller = "DeducationDealDetail", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 260402, Parent_ID = 2604, Controller = "DeducationDealDetail", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 260403, Parent_ID = 2604, Controller = "DeducationDealDetail", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //StaffingRulling
                objects.Add(new SecurityObjects() { ID = 27, Parent_ID = null, Controller = "StaffingRulling", Action = "Index", Title = "حکم کارگزینی", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2701, Parent_ID = 27, Controller = "StaffingRulling", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2702, Parent_ID = 27, Controller = "StaffingRulling", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2703, Parent_ID = 27, Controller = "StaffingRulling", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //StaffingRullDetail
                objects.Add(new SecurityObjects() { ID = 2704, Parent_ID = 27, Controller = "StaffingRullDetail", Action = "Index", Title = "جزئیات حکم کارگزینی", System = "Salary", Section = "تعاریف پرسنلی", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 270401, Parent_ID = 2704, Controller = "StaffingRullDetail", Action = "Create", Title = "جدید", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 270402, Parent_ID = 2704, Controller = "StaffingRullDetail", Action = "Update", Title = "ویرایش", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 270403, Parent_ID = 2704, Controller = "StaffingRullDetail", Action = "Destroy", Title = "حذف", System = "Salary", Section = "تعاریف پرسنلی", Type = "Button" });

                //RecordFunction
                objects.Add(new SecurityObjects() { ID = 28, Parent_ID = null, Controller = "RecordFunction", Action = "Index", Title = "ثبت کارکرد", System = "Salary", Section = "محاسبات حقوق", Type = "Page" });
                objects.Add(new SecurityObjects() { ID = 2801, Parent_ID = 28, Controller = "RecordFunction", Action = "Create", Title = "جدید", System = "Salary", Section = "محاسبات حقوق", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2802, Parent_ID = 28, Controller = "RecordFunction", Action = "Update", Title = "ویرایش", System = "Salary", Section = "محاسبات حقوق", Type = "Button" });
                objects.Add(new SecurityObjects() { ID = 2803, Parent_ID = 28, Controller = "RecordFunction", Action = "Destroy", Title = "حذف", System = "Salary", Section = "محاسبات حقوق", Type = "Button" });

                //تعداد = 77

                context.SecurityObjects.AddRange(objects);
                context.SaveChanges();
            }




            #endregion
        }
    }
}
