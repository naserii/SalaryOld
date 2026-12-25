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
    public class WareMeasurmentUnitViewModel
    {
        [DisplayName("شناسه")]
        [Display(Name = "شناسه")]
        [ScaffoldColumn(false)]
        [Bindable(false)]
        public int ID { get; set; }

        [DisplayName("کالا")]
        [Display(Name = "کالا")]
        public virtual WareViewModel Ware { get; set; }
        public int WareID { get; set; }

        /// <summary>
        /// طبقه فروش کالا
        /// </summary>
        [DisplayName("واحد اندازه گیری")]
        [Display(Name = "واحد اندازه گیری")]
        public int SubMeasurementUnitID { get; set; }
        public virtual MeasurementUnitViewModel SubMeasurementUnit { get; set; }

        [DisplayName("عنوان")]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        /// <summary>
        /// نسبت
        /// </summary>
        [DisplayName("نسبت")]
        [Display(Name = "نسبت")]
        public float RatioMeasurementUnit { get; set; }

        /// <summary>
        /// حدود پذیرش
        /// </summary>
        [DisplayName("حدود پذیرش")]
        [Display(Name = "حدود پذیرش")]
        public int AcceptationRange { get; set; }

        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
