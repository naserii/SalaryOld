using Salary.Model;
using Salary.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Bussiness
{
    public class TypeManagementBL
    {
        private UnitOfWork unitofwork = new UnitOfWork();
        public List<TypeManagement> Select(string RelatedTable)
        {
            List<TypeManagement> records = unitofwork.TypeManagementRepository.Get(q => q.RelatedTable == RelatedTable).ToList();
            return records;
        }
    }
}
