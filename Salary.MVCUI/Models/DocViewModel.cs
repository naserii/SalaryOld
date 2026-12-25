using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Salary.MVCUI.Models
{
    public class DocViewModel
    {
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int Id { get; set; }

        [DisplayName("شناسه سند")]
        public string DocId { get; set; }

        [DisplayName("شماره سند")]
        public string DocNo { get; set; }

        [DisplayName("تاریخ سند")]
        public DateTime DocDate { get; set; }

        [DisplayName("تاریخ سند")]
        public string DocDateStr { get; set; }

        [DisplayName("توضیحات")]
        public string Comment { get; set; }

        [DisplayName("شماره عطف")]
        public string ReferenceNo { get; set; }

        [DisplayName("شماره فرعی")]
        public string SubNo { get; set; }

        [DisplayName("نوع سند")]
        public string DocType { get; set; }

        [DisplayName("وضعیت سند")]
        public string DocStatsus { get; set; }

        [DisplayName("سیستم صادر کننده")]
        public string IssuedSystem { get; set; }

        [DisplayName("کاربر صادر کننده")]
        public string Issuer { get; set; }

        [DisplayName("معین")]
        public string MoeinId { get; set; }

        [DisplayName("معین")]
        public string MoeinTitle { get; set; }

        [DisplayName("انتخاب شرح معین")]
        public string MoeinDescriptionId { get; set; }

        [DisplayName("ورود شرح معین")]
        public string MoeinDescription { get; set; }

        [DisplayName("شرح معین")]
        public string MoeinDescriptionTitle { get; set; }

        [DisplayName("بدهکار")]
        [Required(ErrorMessage = "لطفا بدهکار را وارد نمایید ", AllowEmptyStrings = false)]
        [RegularExpression("^[0-9]{1,20}( *, *[0-9]{1,20})*$", ErrorMessage = "لطفا بدهکار را وارد نمایید ")]
        public decimal Debit { get; set; }

        [DisplayName("بستانکار")]
        [Required(ErrorMessage = "لطفا بستانکار را وارد نمایید ", AllowEmptyStrings = false)]
        [RegularExpression("^[0-9]{1,20}( *, *[0-9]{1,20})*$", ErrorMessage = "لطفا بستانکار را وارد نمایید ")]
        public decimal Credit { get; set; }

        [DisplayName("شماره مدرک")]
        public string MadrakNo { get; set; }

        [DisplayName("تاریخ مدرک")]
        public DateTime MadrakDate { get; set; }

        [DisplayName("تاریخ مدرک")]
        public string MadrakDateStr { get; set; }

        [DisplayName("تعداد")]
        public string Count { get; set; }

        [DisplayName("نوع ارز")]
        public string CurrencyTypeId { get; set; }

        [DisplayName("نوع ارز")]
        public string CurrencyTypeTitle { get; set; }

        [DisplayName("مبلغ ارز")]
        public decimal CurrencyAmount { get; set; }

        [DisplayName("جمع بدهکار")]
        public decimal SumDebit { get; set; }

        [DisplayName("جمع بستانکار")]
        public decimal SumCredit { get; set; }

        [DisplayName("مانده")]
        public decimal Remain { get; set; }

        [DisplayName("تفضیلی 1")]
        public string Tafzili1Id { get; set; }

        [DisplayName("تفضیلی 1")]
        public string Tafzili1Title { get; set; }

        [DisplayName("تفضیلی 2")]
        public string Tafzili2Id { get; set; }

        [DisplayName("تفضیلی 2")]
        public string Tafzili2Title { get; set; }

        [DisplayName("تفضیلی 3")]
        public string Tafzili3Id { get; set; }

        [DisplayName("تفضیلی 3")]
        public string Tafzili3Title { get; set; }

        [DisplayName("تفضیلی 4")]
        public string Tafzili4Id { get; set; }

        [DisplayName("تفضیلی 4")]
        public string Tafzili4Title { get; set; }

        [DisplayName("تفضیلی 5")]
        public string Tafzili5Id { get; set; }

        [DisplayName("تفضیلی 5")]
        public string Tafzili5Title { get; set; }

        [DisplayName("تفضیلی 6")]
        public string Tafzili6Id { get; set; }

        [DisplayName("تفضیلی 6")]
        public string Tafzili6Title { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        [DisplayName("معین تعدادی")]
        public bool IsTedadi { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        [DisplayName("معین ارزی")]
        public bool IsCurrency { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        [DisplayName("ارتباط با شماره مدرک")]
        public bool IsRelationByMadrakNo { get; set; }

        [ScaffoldColumn(false)]
        [Bindable(false)]
        [DisplayName("تعداد سطوح تفضیلی")]
        public int TafziliLevelCount { get; set; }

        [DisplayName("شناسه های بارنامه")]
        public string BillofLadingIds { get; set; }

        [DisplayName("شناسه محاسبه حقوق")]
        public string SalaryCalculationID { get; set; }

        [DisplayName("شناسه تسویه حساب")]
        public string SettlementID { get; set; }

        [DisplayName("شناسه تسویه کسورات توافقی")]
        public string SettlementsDeductionDealID { get; set; }

    }
}