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
    public class DeducationDealConfig : EntityTypeConfiguration<DeducationDeal>
    {
        public DeducationDealConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.PersonnelID).IsRequired();
            this.Property(x => x.TotalPrice).IsRequired();
            this.Property(x => x.NumberOfInstallments).IsRequired();

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.ToTable("DeducationDeal");
            this.HasRequired(q => q.DeducationDealType)
             .WithMany()
             .HasForeignKey(x => x.DeducationDealTypelID)
             .WillCascadeOnDelete(false);

        }
    }
}
