using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Salary.Model
{
    public class SecurityObjectsConfig : EntityTypeConfiguration<SecurityObjects>
    {
        public SecurityObjectsConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.ToTable("SecurityObjects");
        }
    }
}
