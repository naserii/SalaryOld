using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Base.ServiceLayer.ViewModels
{
    public class CompanyAttachmentViewModel
    {
        /// <summary>
        /// شناسه جدول
        /// </summary>
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }
        
        /// <summary>
        ///نوع فایل مثلا
        ///word
        ///می باشد
        /// </summary>
        [DisplayName("نوع فایل")]
        [Display(Name = "نوع فایل")]
        public string ContentType { get; set; }
        
        /// <summary>
        /// محتوای فایل
        /// </summary>
        public byte[] Data { get; set; }
        
        /// <summary>
        /// نام فایل
        /// </summary>
        [DisplayName("نام فایل")]
        [Display(Name = "نام فایل")]
        public string FileName { get; set; }
        
        /// <summary>
        ///کلید خارجی با  شرکت
        /// </summary>
        //public virtual CompanyViewModel Company { get; set; }
        
        public int CompanyID { get; set; }
       
        /// <summary>
        /// تاریخ ثبت
        /// </summary>
        [DisplayName("کاربر")]
        [Display(Name = "کاربر")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public DateTime CreateDate { get; set; }
        
        [DisplayName("تاریخ ثبت")]
        [Display(Name = "تاریخ ثبت")]
        public int UserID { get; set; }
    }
}
