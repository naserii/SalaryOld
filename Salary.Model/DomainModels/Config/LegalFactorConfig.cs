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
    public class LegalFactorConfig :EntityTypeConfiguration<LegalFactor>
    {
        public LegalFactorConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.Title).IsRequired().HasMaxLength(250);

            this.Property(x => x.KindID).IsRequired();
            this.Property(x => x.ContinutyID).IsRequired();
            this.Property(x => x.CashItemID).IsRequired();
            this.Property(x => x.NatureID).IsRequired();

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");
            this.ToTable("LegalFactor");

        }
    }
}
