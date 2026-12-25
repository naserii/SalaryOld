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
    public class PersonnelOptionConfig :EntityTypeConfiguration<PersonnelOption>
    {
        public PersonnelOptionConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.PersonnelID).IsRequired();
            this.Property(x => x.DetailedCode).IsRequired();
            this.Property(x => x.IsInsuranceable).IsRequired();
            this.Property(x => x.IsTaxable).IsRequired();

            this.Property(x => x.CreateDate).HasColumnType("datetime2");
            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.ToTable("PersonnelOption");
            //this.HasRequired(q => q.Housing)
            // .WithMany()
            // .HasForeignKey(x => x.HousingID)
            // .WillCascadeOnDelete(false);

            //this.HasRequired(q => q.UseCar)
            //.WithMany()
            //.HasForeignKey(x => x.UseCarID)
            //.WillCascadeOnDelete(false);
        }
    }
}
