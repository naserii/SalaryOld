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
    public class TaxExemptionDetailConfig :EntityTypeConfiguration<TaxExemptionDetail>
    {
        public TaxExemptionDetailConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.SalariesFrom).IsRequired();
            this.Property(x => x.SalariesTo).IsRequired();
            this.Property(x => x.AnnualSalary).IsRequired();
            this.Property(x => x.SalaryAfterExemp).IsRequired();
            this.Property(x => x.Rate).IsRequired();
            this.Property(x => x.AnnualTax).IsRequired();
            this.Property(x => x.MonthlyTax).IsRequired();
            this.Property(x => x.IsFirst).IsRequired();
            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");
            this.ToTable("TaxExemptionDetail");
            this.HasRequired(q => q.TaxExemption)
             .WithMany()
             .HasForeignKey(x => x.TaxExemptionID)
             .WillCascadeOnDelete(false);
        }
    }
}
