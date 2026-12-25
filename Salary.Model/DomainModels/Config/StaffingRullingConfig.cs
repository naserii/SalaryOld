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
    public class StaffingRullingConfig :EntityTypeConfiguration<StaffingRulling>
    {
        public StaffingRullingConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            this.Property(x => x.HairTypeID).IsRequired();
            this.Property(x => x.JobTypeID).IsRequired();
            this.Property(x => x.CostCenterID).IsRequired();

            this.Property(x => x.EffectiveDate).HasColumnType("datetime2");
            this.Property(x => x.RegisterDate).HasColumnType("datetime2");
            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.ToTable("StaffingRulling");

            this.HasRequired(q => q.HairType).WithMany().HasForeignKey(x => x.HairTypeID).WillCascadeOnDelete(false);
            this.HasRequired(q => q.JobsType).WithMany().HasForeignKey(x => x.JobTypeID).WillCascadeOnDelete(false);

        }
    }
}
