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
    public class SaleAgentsViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
    }

    public class LegalNaturalTypeViewModel
    {
        public int ID { get; set; }
        public virtual NaturalPersonViewModel NaturalPerson { get; set; }
        public int? NaturalPersonID { get; set; }
        public virtual LegalPersonViewModel LegalPerson { get; set; }
        public int? LegalPersonID { get; set; }

        public bool Type { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }

        public virtual ICollection<PersonAdditionalInfoViewModel> PersonAdditionalInfos { get; set; }
    }
}
