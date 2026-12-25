using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base.ServiceLayer.ViewModels
{
    public class OrganizationPositionViewModel
    {
        public int ID { get; set; }
        public bool Active { get; set; }
        public int NaturalPersonID { get; set; }
        public virtual NaturalPersonViewModel NaturalPerson { get; set; }
        public int OrganizationRoleID { get; set; }
        public virtual OrganizationRoleViewModel OrganizationRole { get; set; }
        public int UserID { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
