using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    [DisplayName("تنظیمات پرسنل")]
    public class PersonnelOption
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public int ID { get; set; }

        /// <summary>
        /// شناسه پرسنل
        /// </summary>
        [DisplayName("پرسنل")]
        [Display(Name = "پرسنل")]
        [Required(ErrorMessage  = "پرسنل را انتخاب کنید")]
        public int PersonnelID { get; set; }
        /// <summary>
        /// كد تفصيلي
        /// </summary>
        [DisplayName("كد تفصيلي")]
        [Display(Name = "كد تفصيلي")]
        public string DetailedCode { get; set; }
        /// <summary>
        /// بيمه پذير
        /// </summary>
        [DisplayName("بيمه پذير")]
        [Display(Name = "بيمه پذير")]
        public bool IsInsuranceable { get; set; }
        /// <summary>
        /// ماليات پذير
        /// </summary>
        [DisplayName("ماليات پذير")]
        [Display(Name = "ماليات پذير")]
        public bool IsTaxable { get; set; }
        /// <summary>
        /// استفاده از مسکن سازمان با اثاثه-استفاده از مسکن سازمان بدون اثاثه
        /// </summary>

        [DisplayName("استفاده از مسکن")]
        [Display(Name = "استفاده از مسکن")]
        [Required(ErrorMessage  = "استفاده از مسکن را انتخاب کنید")]
        public int Housing { get; set; }
        /// <summary>
        /// استفاده از خودرو سازمان با راننده-استفاده از خودرو سازمان بدون راننده
        /// </summary>
        [DisplayName("استفاده از خودرو")]
        [Display(Name = "استفاده از خودرو")]
        [Required(ErrorMessage  = "استفاده از خودرو را انتخاب کنید")]
        public int UseCar { get; set; }

        [DisplayName("تاریخ ایجاد")]
        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreateDate { get; set; }


        [DisplayName("کاربر ایجاد کننده")]
        [Display(Name = "کاربر ایجاد کننده")]
        public int CreateUserID { get; set; }


        [DisplayName("تاریخ ویرایش")]
        [Display(Name = "تاریخ ویرایش")]
        public DateTime LastUpdateDate { get; set; }



        [DisplayName("کاربر ویرایش کننده")]
        [Display(Name = "کاربر ویرایش کننده")]
        public int LastUpdateUserID { get; set; }
    }
}
