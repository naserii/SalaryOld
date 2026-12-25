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
    public class LeaveSettingConfig :EntityTypeConfiguration<LeaveSetting>
    {
        public LeaveSettingConfig()
        {
            this.HasKey(x => x.ID);
            this.Property(x => x.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            this.Property(x => x.Format).IsRequired();

            this.Property(x => x.LastUpdateDate).HasColumnType("datetime2");

            this.ToTable("LeaveSetting");

        }
    }
}
