using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Salary.Model
{
    public class AccountingSettingsConfig : EntityTypeConfiguration<AccountingSettings>
    {
        public AccountingSettingsConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            this.ToTable("AccountingSettings");

        }

    }
}
