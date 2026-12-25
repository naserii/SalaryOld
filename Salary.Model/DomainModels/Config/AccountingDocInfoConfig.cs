using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class AccountingDocInfoConfig : EntityTypeConfiguration<AccountingDocInfo>
    {
        public AccountingDocInfoConfig()
        {
            this.HasKey(x => x.Id);
            this.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.CreateDate).IsRequired().HasColumnType("datetime2");
            this.Property(x => x.SourceEntityId).IsRequired();
            this.Property(x => x.SourceEntityType).IsRequired();
            this.Property(x => x.DocType).IsRequired();
            this.Property(x => x.DocId).IsRequired();
            this.Property(x => x.UserId).IsRequired();
            this.ToTable("AccountingDocInfo");
        }
    }
}
