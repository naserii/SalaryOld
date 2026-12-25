using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    [DisplayName("لاگ داده")]
    public class DBLogsViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        public long ID { get; set; }

        [DisplayName("شناسه والد")]
        [Display(Name = "شناسه والد")]
        public long? Parent_ID { get; set; }

        [DisplayName("نام جدول")]
        [Display(Name = "نام جدول")]
        public string TableNameEN { get; set; }

        [DisplayName("نام فرم")]
        [Display(Name = "نام فرم")]
        public string TableNameFA { get; set; }

        [DisplayName("شناسه رکورد")]
        [Display(Name = "شناسه رکورد")]
        public int RecordID { get; set; }

        [DisplayName("شناسه کاربر")]
        [Display(Name = "شناسه کاربر")]
        public int UserID { get; set; }

        [DisplayName("عملیات")]
        [Display(Name = "عملیات")]
        public string Action { get; set; }

        [DisplayName("داده")]
        [Display(Name = "داده")]
        public string XMLData { get; set; }

        [DisplayName("داده")]
        [Display(Name = "داده")]
        public string HtmlData { get; set; }

        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        public DateTime Date { get; set; }


        [DisplayName("تاریخ")]
        [Display(Name = "تاریخ")]
        [NotMapped]
        public string DateStr { get; set; }

        [DisplayName("نام کاربری")]
        [Display(Name = "نام کاربری")]
        [NotMapped]
        public string UserName { get; set; }
    }
}
