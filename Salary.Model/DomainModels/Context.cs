using Salary.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Migrations;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Model
{
    public class Context : DbContext
    {
        public string UserId { get; set; }
        public DbSet<FunctionalFactor> FunctionalFactor { get; set; }
        public DbSet<LegalFactor> LegalFactor { get; set; }
        public DbSet<RulingFactor> RulingFactor { get; set; }
        public DbSet<JobsType> JobsType { get; set; }
        public DbSet<HairType> HairType { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<EmploymentSentence> EmploymentSentence { get; set; }
        public DbSet<InsuranceCalculationSettings> InsuranceCalculationSettings { get; set; }
        public DbSet<LeaveCalculationSettings> LeaveCalculationSettings { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<DeducationDeal> DeducationDeal { get; set; }
        public DbSet<DeducationDealDetail> DeducationDealDetail { get; set; }
        public DbSet<DeducationDealType> DeducationDealType { get; set; }
        public DbSet<LeaveSetting> LeaveSetting { get; set; }
        public DbSet<PaymentOption> PaymentOption { get; set; }
        public DbSet<PersonnelInsuranceOption> PersonnelInsuranceOption { get; set; }
        public DbSet<PersonnelOption> PersonnelOption { get; set; }
        public DbSet<StaffingRulling> StaffingRulling { get; set; }
        public DbSet<StaffingRullDetail> StaffingRullDetail { get; set; }
        public DbSet<TaxExemption> TaxExemption { get; set; }
        public DbSet<TaxExemptionDetail> TaxExemptionDetail { get; set; }
        
        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<RecordFunction> RecordFunction { get; set; }
        public DbSet<PersonnelLeaves> PersonnelLeaves { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<SalaryCalculations> SalaryCalculations { get; set; }
        public DbSet<SalaryCalculationsDeductionDeals> SalaryCalculationsDeductionDeals { get; set; }
        public DbSet<SalaryCalculationsInsurance> SalaryCalculationsInsurance { get; set; }
        public DbSet<SalaryCalculationsLegalFactors> SalaryCalculationsLegalFactors { get; set; }
        public DbSet<SalaryCalculationsTax> SalaryCalculationsTax { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<Settlements> Settlements { get; set; }
        public DbSet<SettlementsDeductionDeals> SettlementsDeductionDeals { get; set; }
        public DbSet<SettlementsLeaves> SettlementsLeaves { get; set; }
        public DbSet<SettlementsLegalFactors> SettlementsLegalFactors { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<AccountingDocInfo> AccountingDocInfo { get; set; }
        public DbSet<AccountingSettings> AccountingSettings { get; set; }
        public DbSet<AccountingSettingsDeductionDeal> AccountingSettingsDeductionDeal { get; set; }
        public DbSet<AccountingSettingsLegalFactor> AccountingSettingsLegalFactor { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<TypeManagement> TypeManagement { get; set; }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public DbSet<DBLogs> DBLogs { get; set; }
        public DbSet<SecurityObjects> SecurityObjects { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        
        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        public Context()
        {
            //برای بار اول
            //1 Enable-Migrations -Force

            //بعد از اضافه کردن فیلد یا تغییر مدل
            //2 Add-Migration MigrationsName

            //برای بروز کردن دیتا بیس
            //3 Update-Database

            Database.SetInitializer(new MigrateDatabaseToLatestVersion<Context, Migrations.Configuration>("Context"));

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new FunctionalFactorConfig());
            modelBuilder.Configurations.Add(new LegalFactorConfig());
            modelBuilder.Configurations.Add(new RulingFactorConfig());
            modelBuilder.Configurations.Add(new HairTypeConfig());
            modelBuilder.Configurations.Add(new JobsTypeConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new DeducationDealConfig());
            modelBuilder.Configurations.Add(new DeducationDealDetailConfig());
            modelBuilder.Configurations.Add(new DeducationDealTypeConfig());
            
            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new EmploymentSentenceConfig());
            modelBuilder.Configurations.Add(new InsuranceCalculationSettingsConfig());
            modelBuilder.Configurations.Add(new LeaveCalculationSettingsConfig());
            
            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new LeaveSettingConfig());
            modelBuilder.Configurations.Add(new PaymentOptionConfig());
            modelBuilder.Configurations.Add(new PersonnelInsuranceOptionConfig());
            modelBuilder.Configurations.Add(new PersonnelOptionConfig());
            modelBuilder.Configurations.Add(new RecordFunctionConfig());
            modelBuilder.Configurations.Add(new StaffingRullingConfig());
            modelBuilder.Configurations.Add(new StaffingRullDetailConfig());
            modelBuilder.Configurations.Add(new TaxExemptionConfig());
            modelBuilder.Configurations.Add(new TaxExemptionDetailConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new SalaryCalculationsConfig());
            modelBuilder.Configurations.Add(new SalaryCalculationsDeductionDealsConfig());
            modelBuilder.Configurations.Add(new SalaryCalculationsInsuranceConfig());
            modelBuilder.Configurations.Add(new SalaryCalculationsLegalFactorsConfig());
            modelBuilder.Configurations.Add(new SalaryCalculationsTaxConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new SettlementsConfig());
            modelBuilder.Configurations.Add(new SettlementsDeductionDealsConfig());
            modelBuilder.Configurations.Add(new SettlementsLeavesConfig());
            modelBuilder.Configurations.Add(new SettlementsLegalFactorsConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new AccountingDocInfoConfig());
            modelBuilder.Configurations.Add(new AccountingSettingsConfig());
            modelBuilder.Configurations.Add(new AccountingSettingsDeductionDealConfig());
            modelBuilder.Configurations.Add(new AccountingSettingsLegalFactorConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new TypeManagementConfig());

            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Configurations.Add(new DBLogsConfig());
            modelBuilder.Configurations.Add(new SecurityObjectsConfig());
            modelBuilder.Configurations.Add(new PermissionsConfig());
           
            //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            int result = 0;
            try
            {
                result = base.SaveChanges();
                if (result == 0)
                    return 1;
                else
                    return result;
            }
            catch (DbEntityValidationException ex)
            {

                string errorMsg;
                foreach (var eve in ex.EntityValidationErrors)
                {
                    Logger.SaveLog(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State), LogType.Warn);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Logger.SaveLog(string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage), LogType.Warn);
                    }
                }

                foreach (var eve in ex.EntityValidationErrors)
                {
                    errorMsg = string.Empty;

                    Logger.SaveLog(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State), LogType.Warn);

                    foreach (var ve in eve.ValidationErrors)
                        errorMsg += string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);

                    Logger.SaveLog(errorMsg, LogType.Warn);
                }
                return -4;
            }

            catch (DbUpdateConcurrencyException ex)
            {
                Logger.SaveLog(" DbUpdateConcurrencyException " + ex.Message, LogType.Error, ex);
                return -3;
            }
            catch (DbUpdateException updateException)
            {
                Logger.SaveLog(" DbUpdateException " + updateException.Message, LogType.Error, updateException);
                return -2;
            }
            catch (Exception ex)
            {
                Logger.SaveLog(ex.Message, LogType.Error, ex);
                return -1;
            }
        }
    }

}