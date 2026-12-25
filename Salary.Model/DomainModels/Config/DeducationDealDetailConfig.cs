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
    public class DeducationDealDetailConfig : EntityTypeConfiguration<DeducationDealDetail>
    {
        public DeducationDealDetailConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.InstallmentNumber).IsRequired();
            this.Property(x => x.DeducationDealID).IsRequired();
            this.Property(x => x.Amount).IsRequired();
            this.Property(x => x.Date).HasColumnType("datetime2");

            this.ToTable("DeducationDealDetail");
            this.HasRequired(q => q.DeducationDeal)
             .WithMany()
             .HasForeignKey(x => x.DeducationDealID)
             .WillCascadeOnDelete(false);
        }
    }
}
