using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class SalaryCalculationsLegalFactorsConfig : EntityTypeConfiguration<SalaryCalculationsLegalFactors>
    {
        public SalaryCalculationsLegalFactorsConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            this.Property(x => x.Year).IsRequired();
            this.Property(x => x.Month).IsRequired();
            this.Property(x => x.PersonnelID).IsRequired();

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.HasRequired(q => q.LegalFactor).WithMany().HasForeignKey(x => x.LegalFactorID).WillCascadeOnDelete(false);
            this.HasRequired(q => q.EmploymentSentence).WithMany().HasForeignKey(x => x.EmploymentSentenceID).WillCascadeOnDelete(false);

            this.ToTable("SalaryCalculationsLegalFactors");

        }
    }
}
