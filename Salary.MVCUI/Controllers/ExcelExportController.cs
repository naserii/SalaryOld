using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
using OfficeOpenXml;
using Salary.Bussiness;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class ExcelExportController : Controller
    {
        // GET: ExcelExport
        public ActionResult Index(string ObjectName, string System, int OrganizationCalenderID = 0)
        {

            FileInfo TemplateFile = new FileInfo(Server.MapPath("~/Content/Template.xlsx"));


            ExcelPackage objExcelPackage = new ExcelPackage(TemplateFile, true);
            ExcelWorksheet worksheet = objExcelPackage.Workbook.Worksheets[1];

            CompanyViewModel Company = new CompanyViewModel();
            CompanyWebAPIHelper Companyhelper = new CompanyWebAPIHelper();
            Company = Companyhelper.Select()[0];

            UserViewModel user = Session[AppConfiguration.UserSessionName] as UserViewModel;
            string FullName = user.NaturalPerson.Name + " " + user.NaturalPerson.Family;
            if (FullName.Trim() == "")
            {
                FullName = user.UserName;
            }

            //worksheet.Cells[2, 2].Value = FullName; //کاربر
            worksheet.Cells[2, 2].Value = Company.CompanyName; //نام شرکت
            worksheet.Cells[2, 9].Value = Hico.Common.DateConvert.ShowDate(DateTime.Now); //تاریخ
            if (System == "Base")
            {
                switch (ObjectName)
                {
                    case "User":
                        worksheet.Name = "کاربر ها";
                        UserWebAPIHelper UserWebAPIHelper = new UserWebAPIHelper();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(UserWebAPIHelper.Select2(), true);
                        break;
                }
            }
            else if (System == "Salary")
            {
                switch (ObjectName)
                {
                    case "DeducationDeal":
                        worksheet.Name = "کسورات توافقی";
                        DeducationDealBL DeducationDealBL = new DeducationDealBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(DeducationDealBL.Select(), true);
                        break;
                    case "DeducationDealDetail":
                        worksheet.Name = "جزییات کسورات توافقی";
                        DeducationDealDetailBL DeducationDealDetailBL = new DeducationDealDetailBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(DeducationDealDetailBL.Select(), true);
                        break;
                    case "DeducationDealType":
                        worksheet.Name = "انواع کسورات توافقی";
                        DeducationDealTypeBL DeducationDealTypeBL = new DeducationDealTypeBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(DeducationDealTypeBL.Select(), true);
                        break;
                    case "FunctionalFactor":
                        worksheet.Name = "عوامل کارکردی";
                        FunctionalFactorBL FunctionalFactorBL = new FunctionalFactorBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(FunctionalFactorBL.Select(), true);
                        break;
                    case "HairType":
                        worksheet.Name = "انواع استخدام";
                        HairTypeBL HairTypeBL = new HairTypeBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(HairTypeBL.Select(), true);
                        break;
                    case "JobsType":
                        worksheet.Name = "انواع شغل";
                        JobsTypeBL JobsTypeBL = new JobsTypeBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(JobsTypeBL.Select(), true);
                        break;
                    case "LegalFactor":
                        worksheet.Name = "عوامل حقوقی";
                        LegalFactorBL LegalFactorBL = new LegalFactorBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(LegalFactorBL.Select(), true);
                        break;
                    case "PersonnelInsuranceOption":
                        worksheet.Name = "تنظیمات بیمه پرسنل";
                        PersonnelInsuranceOptionBL PersonnelInsuranceOptionBL = new PersonnelInsuranceOptionBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(PersonnelInsuranceOptionBL.Select(), true);
                        break;
                    case "PersonnelOption":
                        worksheet.Name = "تنظیمات پرسنل";
                        PersonnelOptionBL PersonnelOptionBL = new PersonnelOptionBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(PersonnelOptionBL.Select(), true);
                        break;
                    case "RecordFunction":
                        worksheet.Name = "ثبت کارکرد";
                        RecordFunctionBL RecordFunctionBL = new RecordFunctionBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(RecordFunctionBL.Select(), true);
                        break;
                    case "RulingFactor":
                        worksheet.Name = "عوامل حکمی";
                        RulingFactorBL RulingFactorBL = new RulingFactorBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(RulingFactorBL.Select(), true);
                        break;
                    case "StaffingRullDetail":
                        worksheet.Name = "جزییات حکم کارگزینی";
                        StaffingRullDetailBL StaffingRullDetailBL = new StaffingRullDetailBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(StaffingRullDetailBL.Select(), true);
                        break;
                    case "StaffingRulling":
                        worksheet.Name = "حکم کارگزینی";
                        StaffingRullingBL StaffingRullingBL = new StaffingRullingBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(StaffingRullingBL.Select(), true);
                        break;
                    case "TaxExemption":
                        worksheet.Name = "معافیتهای مالیاتی";
                        TaxExemptionBL TaxExemptionBL = new TaxExemptionBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(TaxExemptionBL.Select(), true);
                        break;
                    case "TaxExemptionDetail":
                        worksheet.Name = "جزییات معافیت های مالیاتی";
                        TaxExemptionDetailBL TaxExemptionDetailBL = new TaxExemptionDetailBL();
                        worksheet.Cells[1, 1].Value = "نام گزارش : " + worksheet.Name;
                        worksheet.Cells[5, 1].LoadFromCollection(TaxExemptionDetailBL.Select(), true);
                        break;
                }
            }

            var stream = new MemoryStream(objExcelPackage.GetAsByteArray());
            var fileDownloadName = worksheet.Name + "-" + Hico.Common.DateConvert.ShowDate(DateTime.Now) + ".xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(stream, contentType, fileDownloadName);


        }
    }
}