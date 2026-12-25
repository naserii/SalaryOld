using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class LeaveCalculationSettingsConfig : EntityTypeConfiguration<LeaveCalculationSettings>
    {
        public LeaveCalculationSettingsConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            this.Property(x => x.Date).IsRequired();
            this.Property(x => x.Date).HasColumnType("datetime2");

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");
            this.ToTable("LeaveCalculationSettings");

            this.HasRequired(q => q.HairType).WithMany().HasForeignKey(x => x.HairTypeID).WillCascadeOnDelete(false);
            this.HasRequired(q => q.LegalFactor).WithMany().HasForeignKey(x => x.LegalFactorID).WillCascadeOnDelete(false);
        }
    }
}
