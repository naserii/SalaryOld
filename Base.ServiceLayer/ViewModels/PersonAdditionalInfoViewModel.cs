using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace Base.ServiceLayer.ViewModels
{
    public class PersonAdditionalInfoViewModel
    {
        public int ID { get; set; }

        //فیلد های مشترک بین اشخاص حقیقی و حقوقی

        public virtual LegalNaturalTypeViewModel LegalNaturalType { get; set; }
        public int LegalNaturalTypeID { get; set; }

        //فیلد های تخصصی برای اشخاص حقیقی

        public virtual ActivityTypeViewModel ActivityType { get; set; }

        [DisplayName("نوع فعالیت")]
        [Display(Name = "نوع فعالیت")]
        public int? ActivityTypeID { get; set; }

        public virtual CityViewModel City { get; set; }

        [DisplayName("شهر")]
        [Display(Name = "شهر")]
        public int? CityID { get; set; }

        [DisplayName("استان")]
        [Display(Name = "استان")]
        public int? ProvinceID { get; set; }
       
        
        [DisplayName("تاریخ تولد")]
        [Display(Name = "تاریخ تولد")]
        public DateTime? BirthDate { get; set; }
        public string BirthDateStr { get; set; }


        [DisplayName("ایمیل کاری")]
        [Display(Name = "ایمیل کاری")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر وارد کنید")]
        public string Email { get; set; }

        [DisplayName("وب سایت")]
        [Display(Name = "وب سایت")]
        public string WebSite { get; set; }

        [DisplayName("آدرس")]
        [Display(Name = "آدرس")]
        public string Address { get; set; }

        [DisplayName("تلفن")]
        [Display(Name = "تلفن")]
        public string Tel { get; set; }

        [DisplayName("تلفن محل کار")]
        [Display(Name = "تلفن محل کار")]
        public string JobTel { get; set; }

        [DisplayName("فکس")]
        [Display(Name = "فکس")]
        public string Fax { get; set; }

        [DisplayName("موبایل")]
        [Display(Name = "موبایل")]
        public string Mobile { get; set; }

        [DisplayName("کد")]
        [Display(Name = "کد")]
        public string Code { get; set; }


        [DisplayName("سامانه پیامکی")]
        [Display(Name = "سامانه پیامکی")]
        public string SMSSystem { get; set; }


        [DisplayName("توضیحات")]
        [Display(Name = "توضیحات")]
        public string Comment { get; set; }


        [DisplayName("کد اقتصادی")]
        [Display(Name = "کد اقتصادی")]
        public string EconomicCode { get; set; }

        //فیلد های تخصصی برای اشخاص حقوقی


        [DisplayName("ماژول ها")]
        [Display(Name = "ماژول ها")]
        public string Mojule { get; set; }

        [DisplayName("ارتباط با لینک سرور")]
        [Display(Name = "ارتباط با لینک سرور")]
        public bool? ServerLinked { get; set; }

        [DisplayName("ایمیل لینک")]
        [Display(Name = "ایمیل لینک")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر وارد کنید")]
        public string LinkedEmail { get; set; }

        [DisplayName("نام نمایشی")]
        [Display(Name = "نام نمایشی")]
        public string DisplayName { get; set; }

        public int? UserID { get; set; }
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// سازمان مرتبط
        /// </summary>
        public virtual LegalPersonViewModel OrganizationLinked { get; set; }

        [DisplayName("سازمان مرتبط")]
        [Display(Name = "سازمان مرتبط")]
        public int? OrganizationLinkedID { get; set; }

        /// <summary>
        /// شخص مرتبط
        /// </summary>
        public virtual LegalNaturalTypeViewModel PersonLinked { get; set; }

        [DisplayName("شخص مرتبط")]
        [Display(Name = "شخص مرتبط")]
        public int? PersonLinkedID { get; set; }

        //نامشخص
        public string Note { get; set; }
        public bool? SendMarketing { get; set; }
        public string RelationshipType { get; set; }
        public int? LinkedMajule { get; set; }
        //نامشخص


        

        
    }
}
