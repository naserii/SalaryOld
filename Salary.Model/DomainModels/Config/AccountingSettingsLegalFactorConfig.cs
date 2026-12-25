using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Salary.Model
{
    public class AccountingSettingsLegalFactorConfig : EntityTypeConfiguration<AccountingSettingsLegalFactor>
    {
        public AccountingSettingsLegalFactorConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.HasRequired(q => q.LegalFactor).WithMany().HasForeignKey(x => x.LegalFactorID).WillCascadeOnDelete(false);

            this.ToTable("AccountingSettingsLegalFactor");

        }

    }
}
