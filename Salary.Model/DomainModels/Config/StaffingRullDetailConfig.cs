using Salary.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class StaffingRullDetailConfig :EntityTypeConfiguration<StaffingRullDetail>
    {
        public StaffingRullDetailConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.Amount).IsRequired();
            this.Property(x => x.StaffingRullingID).IsRequired();
            this.Property(x => x.RulingFactorID).IsRequired();

            this.ToTable("StaffingRullDetail");
            this.HasRequired(q => q.StaffingRulling)
             .WithMany()
             .HasForeignKey(x => x.StaffingRullingID)
             .WillCascadeOnDelete(false);

            this.HasRequired(q => q.RulingFactor)
            .WithMany()
            .HasForeignKey(x => x.RulingFactorID)
            .WillCascadeOnDelete(false);
        }
    }
}
