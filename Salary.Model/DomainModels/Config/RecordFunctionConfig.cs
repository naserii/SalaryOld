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
    public class RecordFunctionConfig :EntityTypeConfiguration<RecordFunction>
    {
        public RecordFunctionConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
           
            this.Property(x => x.Year).IsRequired();
            this.Property(x => x.Month).IsRequired();
            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");
            this.Property(x => x.FunctionalFactorID).IsRequired();
            this.Property(x => x.PersonnelID).IsRequired();
            this.Property(x => x.Number).IsRequired();
            this.Property(x => x.Hour).IsRequired();
            this.Property(x => x.Min).IsRequired();

            this.ToTable("RecordFunction");
            this.HasRequired(q => q.FunctionalFactor)
             .WithMany()
             .HasForeignKey(x => x.FunctionalFactorID)
             .WillCascadeOnDelete(false);
        }
    }
}
