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


namespace Common.ServiceLayer.ViewModels
{
    public class WareViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("عنوان کالا")]
        [Display(Name = "عنوان کالا")]
        [Required(ErrorMessage = "عنوان کالا را وارد کنید")]
        public string Title { get; set; }

        [DisplayName("ماهیت")]
        [Display(Name = "ماهیت")]
        [Required(ErrorMessage = "ماهیت کالا را انتخاب کنید")]
        public int Nature { get; set; } //ماهیت در گروه اصلی هست ؟

        [DisplayName("کد کالا")]
        [Display(Name = "کد کالا")]
        [Required(ErrorMessage = "کد کالا را وارد کنید")]
        public string Code { get; set; }

        [DisplayName("گروه اصلی")]
        [Display(Name = "گروه اصلی")]
        [Required(ErrorMessage = "گروه اصلی را انتخاب کنید")]
        public int MainGroupID { get; set; }
        public virtual MainGroupViewModel MainGroup { get; set; }

        [DisplayName("واحد اندازه گیری اصلی")]
        [Display(Name = "واحد اندازه گیری اصلی")]
        [Required(ErrorMessage = "واحد اندازه گیری اصلی را انتخاب کنید")]
        public int MainMeasurementUnitID { get; set; }
        public MeasurementUnitViewModel MainMeasurementUnit { get; set; }

        [DisplayName("واحد اندازه گیری فرعی پیش فرض")]
        [Display(Name = "واحد اندازه گیری فرعی پیش فرض")]
        // [Required(ErrorMessage = "واحد اندازه گیری فرعی پیش فرض را انتخاب کنید")]
        public int? DefaultMeasurmentUnitID { get; set; }
        public virtual WareMeasurmentUnitViewModel DefaultMeasurmentUnit { get; set; }

        /// <summary>
        /// تصاویر
        /// </summary>
        public virtual ICollection<WarePictureViewModel> Pictures { get; set; }

        /// <summary>
        /// ضمائم
        /// </summary>
        public virtual ICollection<WareAttachmentViewModel> Attachments { get; set; }

        /// <summary>
        /// اطلاعات واحد اندازه گیری فرعی
        /// </summary>
        public virtual ICollection<WareMeasurmentUnitViewModel> MeasurmentUnits { get; set; }
        public WareMeasurmentUnitViewModel WareMeasurmentUnits { get; set; }

        /// <summary>
        /// اطلاعات ساخت
        /// </summary>
        public virtual ICollection<PieceWareViewModel> PieceWares { get; set; }
        public PieceWareViewModel Pieces { get; set; }

        /// <summary>
        /// گروه های فرعی
        /// </summary>
        public virtual ICollection<WareGroupingViewModel> WareSubGroups { get; set; }

        //اطلاعات فنی

        [DisplayName("مشخصات")]
        [Display(Name = "مشخصات")]
        public string Specifications { get; set; }

        [DisplayName("شماره فنی")]
        [Display(Name = "شماره فنی")]
        public string TechnicalNum { get; set; }

        [DisplayName("ایران کد")]
        [Display(Name = "ایران کد")]
        public int? IranCode { get; set; }

        [DisplayName("کد بین المللی")]
        [Display(Name = "کد بین المللی")]
        public string InterNationalCode { get; set; }

        //اطلاعات ظاهری

        [DisplayName("طول")]
        [Display(Name = "طول")]
        public int Length { get; set; }

        [DisplayName("عرض")]
        [Display(Name = "عرض")]
        public int Width { get; set; }

        [DisplayName("ارتفاع")]
        [Display(Name = "ارتفاع")]
        public int Heitgh { get; set; }

        [DisplayName("حجم")]
        [Display(Name = "حجم")]
        public int Volum { get; set; }
       
        [DisplayName("واحد اندازه گیری")]
        [Display(Name = "واحد اندازه گیری")]
        public int Measurement { get; set; }

        [DisplayName("واحد وزن")]
        [Display(Name = "واحد وزن")]
        public int? WeightUnitID { get; set; }
        public virtual WeightUnitViewModel WeightUnit { get; set; }

        [DisplayName("وزن")]
        [Display(Name = "وزن")]
        public int Weight { get; set; }

        //اطلاعات فروش

        [DisplayName("فروشی")]
        [Display(Name = "فروشی")]
        public bool Saleable { get; set; }

        [DisplayName("مالیات و عوارض")]
        [Display(Name = "مالیات و عوارض")]
        public bool Tax { get; set; }

        [DisplayName("تعریف شده")]
        [Display(Name = "تعریف شده")]
        public bool Declared { get; set; }

        [DisplayName("فعال")]
        [Display(Name = "فعال")]
        public bool Active { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }

        /*xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx*/
        /*
        /// <summary>
        /// مدل
        /// </summary>
        public virtual Model Model { get; set; }
        public int ModelID { get; set; }

        /// <summary>
        /// سایز
        /// </summary>
        public virtual Size Size { get; set; }
        public int SizeID { get; set; }

        /// <summary>
        /// نوع سایز
        /// </summary>
        public virtual SizeType SizeType { get; set; }
        public int SizeTypeID { get; set; }

        /// <summary>
        /// رنگ
        /// </summary>
        public virtual Color Color { get; set; }
        public int ColorID { get; set; }

        /// <summary>
        /// جنسیت
        /// </summary>
        public virtual Sex Sex { get; set; }
        public int SexID { get; set; }

        /// <summary>
        /// درجه
        /// </summary>
        public virtual Degree Degree { get; set; }
        public int DegreeID { get; set; }

        /// <summary>
        /// صفت کالا
        /// </summary>
        public virtual Attribute Attribute { get; set; }
        public int AttributeID { get; set; }
        */

        /// <summary>
        /// زمان سفارش
        /// </summary>
        public int? OrderTime { get; set; }

        /// <summary>
        /// زمان فساد
        /// </summary>
        public int? TimeDecay { get; set; }

        

       
    }
}
