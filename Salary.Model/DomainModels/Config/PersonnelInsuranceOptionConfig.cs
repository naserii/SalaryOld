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
    public class PersonnelInsuranceOptionConfig:EntityTypeConfiguration<PersonnelInsuranceOption>
    {
        public PersonnelInsuranceOptionConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.EffectiveDate).IsRequired();
            this.Property(x => x.PersonnelInsuranceCont).IsRequired();
            this.Property(x => x.EmployerInsuranceCont).IsRequired();
            this.Property(x => x.UnemploymentInsuranceCont).IsRequired();
            this.Property(x => x.EffectiveDate).HasColumnType("datetime2");

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");
            this.ToTable("PersonnelInsuranceOption");

            this.HasRequired(q => q.PersonnelOption)
            .WithMany()
            .HasForeignKey(x => x.PersonnelOptionlID)
            .WillCascadeOnDelete(false);
        }
    }
}
