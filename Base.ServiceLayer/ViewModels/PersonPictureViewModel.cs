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
    public class PersonPictureViewModel
    {
        /// <summary>
        /// شناسه جدول
        /// </summary>
        public int ID { get; set; }
       
        [DisplayName("نوع فایل ضمیمه")]
        [Display(Name = "نوع فایل ضمیمه")]
        public string ContentType { get; set; }
        /// <summary>
        /// محتوای فایل
        /// </summary>
        public byte[] Data { get; set; }
        
        [DisplayName("نام فایل ضمیمه")]
        [Display(Name = "نام فایل ضمیمه")]
        public string FileName { get; set; }
        /// <summary>
        /// کلید خارجی
        /// </summary>
        public int NaturalPersonID { get; set; }

        /// <summary>
        ///  نامه کلید خارجی
        /// </summary>
        public virtual NaturalPersonViewModel NaturalPerson { get; set; }
        /// <summary>
        /// تاریخ ثبت
        /// </summary>
        public DateTime CreateDate { get; set; }
        public int UserID { get; set; }
    }
}
