using System;
using Salary.Model;

namespace Salary.Repository
{
    public class UnitOfWork : IDisposable
    {
        private Context context = new Context();

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<FunctionalFactor> functionalFactorRepository;
        public GenericRepository<FunctionalFactor> FunctionalFactorRepository
        {
            get
            {
                if (functionalFactorRepository == null)
                {
                    functionalFactorRepository = new GenericRepository<FunctionalFactor>(context);
                }
                return functionalFactorRepository;
            }
        }

        private GenericRepository<LegalFactor> legalFactorRepository;
        public GenericRepository<LegalFactor> LegalFactorRepository
        {
            get
            {
                if (legalFactorRepository == null)
                {
                    legalFactorRepository = new GenericRepository<LegalFactor>(context);
                }
                return legalFactorRepository;
            }
        }

        private GenericRepository<RulingFactor> rulingFactorRepository;
        public GenericRepository<RulingFactor> RulingFactorRepository
        {
            get
            {
                if (rulingFactorRepository == null)
                {
                    rulingFactorRepository = new GenericRepository<RulingFactor>(context);
                }
                return rulingFactorRepository;
            }
        }

        private GenericRepository<JobsType> jobsTypeRepository;
        public GenericRepository<JobsType> JobsTypeRepository
        {
            get
            {
                if (jobsTypeRepository == null)
                {
                    jobsTypeRepository = new GenericRepository<JobsType>(context);
                }
                return jobsTypeRepository;
            }
        }

        private GenericRepository<HairType> hairTypeRepository;
        public GenericRepository<HairType> HairTypeRepository
        {
            get
            {
                if (hairTypeRepository == null)
                {
                    hairTypeRepository = new GenericRepository<HairType>(context);
                }
                return hairTypeRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<EmploymentSentence> employmentSentenceRepository;
        public GenericRepository<EmploymentSentence> EmploymentSentenceRepository
        {
            get
            {
                if (employmentSentenceRepository == null)
                {
                    employmentSentenceRepository = new GenericRepository<EmploymentSentence>(context);
                }
                return employmentSentenceRepository;
            }
        }

        private GenericRepository<InsuranceCalculationSettings> insuranceCalculationSettingsRepository;
        public GenericRepository<InsuranceCalculationSettings> InsuranceCalculationSettingsRepository
        {
            get
            {
                if (insuranceCalculationSettingsRepository == null)
                {
                    insuranceCalculationSettingsRepository = new GenericRepository<InsuranceCalculationSettings>(context);
                }
                return insuranceCalculationSettingsRepository;
            }
        }

        private GenericRepository<LeaveCalculationSettings> leaveCalculationSettingsRepository;
        public GenericRepository<LeaveCalculationSettings> LeaveCalculationSettingsRepository
        {
            get
            {
                if (leaveCalculationSettingsRepository == null)
                {
                    leaveCalculationSettingsRepository = new GenericRepository<LeaveCalculationSettings>(context);
                }
                return leaveCalculationSettingsRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<DeducationDeal> deducationDealRepository;
        public GenericRepository<DeducationDeal> DeducationDealRepository
        {
            get
            {
                if (deducationDealRepository == null)
                {
                    deducationDealRepository = new GenericRepository<DeducationDeal>(context);
                }
                return deducationDealRepository;
            }
        }

        private GenericRepository<DeducationDealDetail> deducationDealDetailRepository;
        public GenericRepository<DeducationDealDetail> DeducationDealDetailRepository
        {
            get
            {
                if (deducationDealDetailRepository == null)
                {
                    deducationDealDetailRepository = new GenericRepository<DeducationDealDetail>(context);
                }
                return deducationDealDetailRepository;
            }
        }

        private GenericRepository<DeducationDealType> deducationDealTypeRepository;
        public GenericRepository<DeducationDealType> DeducationDealTypeRepository
        {
            get
            {
                if (deducationDealTypeRepository == null)
                {
                    deducationDealTypeRepository = new GenericRepository<DeducationDealType>(context);
                }
                return deducationDealTypeRepository;
            }
        }

        private GenericRepository<LeaveSetting> leaveSettingRepository;
        public GenericRepository<LeaveSetting> LeaveSettingRepository
        {
            get
            {
                if (leaveSettingRepository == null)
                {
                    leaveSettingRepository = new GenericRepository<LeaveSetting>(context);
                }
                return leaveSettingRepository;
            }
        }

        private GenericRepository<PaymentOption> paymentOptionRepository;
        public GenericRepository<PaymentOption> PaymentOptionRepository
        {
            get
            {
                if (paymentOptionRepository == null)
                {
                    paymentOptionRepository = new GenericRepository<PaymentOption>(context);
                }
                return paymentOptionRepository;
            }
        }

        private GenericRepository<PersonnelInsuranceOption> personnelInsuranceOptionRepository;
        public GenericRepository<PersonnelInsuranceOption> PersonnelInsuranceOptionRepository
        {
            get
            {
                if (personnelInsuranceOptionRepository == null)
                {
                    personnelInsuranceOptionRepository = new GenericRepository<PersonnelInsuranceOption>(context);
                }
                return personnelInsuranceOptionRepository;
            }
        }

        private GenericRepository<PersonnelOption> personnelOptionRepository;
        public GenericRepository<PersonnelOption> PersonnelOptionRepository
        {
            get
            {
                if (personnelOptionRepository == null)
                {
                    personnelOptionRepository = new GenericRepository<PersonnelOption>(context);
                }
                return personnelOptionRepository;
            }
        }

        private GenericRepository<StaffingRullDetail> staffingRullDetailRepository;
        public GenericRepository<StaffingRullDetail> StaffingRullDetailRepository
        {
            get
            {
                if (staffingRullDetailRepository == null)
                {
                    staffingRullDetailRepository = new GenericRepository<StaffingRullDetail>(context);
                }
                return staffingRullDetailRepository;
            }
        }

        private GenericRepository<StaffingRulling> staffingRullingRepository;
        public GenericRepository<StaffingRulling> StaffingRullingRepository
        {
            get
            {
                if (staffingRullingRepository == null)
                {
                    staffingRullingRepository = new GenericRepository<StaffingRulling>(context);
                }
                return staffingRullingRepository;
            }
        }

        private GenericRepository<TaxExemption> taxExemptionRepository;
        public GenericRepository<TaxExemption> TaxExemptionRepository
        {
            get
            {
                if (taxExemptionRepository == null)
                {
                    taxExemptionRepository = new GenericRepository<TaxExemption>(context);
                }
                return taxExemptionRepository;
            }
        }

        private GenericRepository<TaxExemptionDetail> taxExemptionDetailRepository;
        public GenericRepository<TaxExemptionDetail> TaxExemptionDetailRepository
        {
            get
            {
                if (taxExemptionDetailRepository == null)
                {
                    taxExemptionDetailRepository = new GenericRepository<TaxExemptionDetail>(context);
                }
                return taxExemptionDetailRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<RecordFunction> recordFunctionRepository;
        public GenericRepository<RecordFunction> RecordFunctionRepository
        {
            get
            {
                if (recordFunctionRepository == null)
                {
                    recordFunctionRepository = new GenericRepository<RecordFunction>(context);
                }
                return recordFunctionRepository;
            }
        }

        private GenericRepository<PersonnelLeaves> personnelLeavesRepository;
        public GenericRepository<PersonnelLeaves> PersonnelLeavesRepository
        {
            get
            {
                if (personnelLeavesRepository == null)
                {
                    personnelLeavesRepository = new GenericRepository<PersonnelLeaves>(context);
                }
                return personnelLeavesRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<SalaryCalculations> salaryCalculationsRepository;
        public GenericRepository<SalaryCalculations> SalaryCalculationsRepository
        {
            get
            {
                if (salaryCalculationsRepository == null)
                {
                    salaryCalculationsRepository = new GenericRepository<SalaryCalculations>(context);
                }
                return salaryCalculationsRepository;
            }
        }

        private GenericRepository<SalaryCalculationsDeductionDeals> salaryCalculationsDeductionDealsRepository;
        public GenericRepository<SalaryCalculationsDeductionDeals> SalaryCalculationsDeductionDealsRepository
        {
            get
            {
                if (salaryCalculationsDeductionDealsRepository == null)
                {
                    salaryCalculationsDeductionDealsRepository = new GenericRepository<SalaryCalculationsDeductionDeals>(context);
                }
                return salaryCalculationsDeductionDealsRepository;
            }
        }

        private GenericRepository<SalaryCalculationsInsurance> salaryCalculationsInsuranceRepository;
        public GenericRepository<SalaryCalculationsInsurance> SalaryCalculationsInsuranceRepository
        {
            get
            {
                if (salaryCalculationsInsuranceRepository == null)
                {
                    salaryCalculationsInsuranceRepository = new GenericRepository<SalaryCalculationsInsurance>(context);
                }
                return salaryCalculationsInsuranceRepository;
            }
        }

        private GenericRepository<SalaryCalculationsLegalFactors> salaryCalculationsLegalFactorsRepository;
        public GenericRepository<SalaryCalculationsLegalFactors> SalaryCalculationsLegalFactorsRepository
        {
            get
            {
                if (salaryCalculationsLegalFactorsRepository == null)
                {
                    salaryCalculationsLegalFactorsRepository = new GenericRepository<SalaryCalculationsLegalFactors>(context);
                }
                return salaryCalculationsLegalFactorsRepository;
            }
        }

        private GenericRepository<SalaryCalculationsTax> salaryCalculationsTaxRepository;
        public GenericRepository<SalaryCalculationsTax> SalaryCalculationsTaxRepository
        {
            get
            {
                if (salaryCalculationsTaxRepository == null)
                {
                    salaryCalculationsTaxRepository = new GenericRepository<SalaryCalculationsTax>(context);
                }
                return salaryCalculationsTaxRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<Settlements> settlementsRepository;
        public GenericRepository<Settlements> SettlementsRepository
        {
            get
            {
                if (settlementsRepository == null)
                {
                    settlementsRepository = new GenericRepository<Settlements>(context);
                }
                return settlementsRepository;
            }
        }

        private GenericRepository<SettlementsDeductionDeals> settlementsDeductionDealsRepository;
        public GenericRepository<SettlementsDeductionDeals> SettlementsDeductionDealsRepository
        {
            get
            {
                if (settlementsDeductionDealsRepository == null)
                {
                    settlementsDeductionDealsRepository = new GenericRepository<SettlementsDeductionDeals>(context);
                }
                return settlementsDeductionDealsRepository;
            }
        }

        private GenericRepository<SettlementsLeaves> settlementsLeavesRepository;
        public GenericRepository<SettlementsLeaves> SettlementsLeavesRepository
        {
            get
            {
                if (settlementsLeavesRepository == null)
                {
                    settlementsLeavesRepository = new GenericRepository<SettlementsLeaves>(context);
                }
                return settlementsLeavesRepository;
            }
        }

        private GenericRepository<SettlementsLegalFactors> settlementsLegalFactorsRepository;
        public GenericRepository<SettlementsLegalFactors> SettlementsLegalFactorsRepository
        {
            get
            {
                if (settlementsLegalFactorsRepository == null)
                {
                    settlementsLegalFactorsRepository = new GenericRepository<SettlementsLegalFactors>(context);
                }
                return settlementsLegalFactorsRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<AccountingDocInfo> accountingDocInfoRepository;
        public GenericRepository<AccountingDocInfo> AccountingDocInfoRepository
        {
            get
            {
                if (accountingDocInfoRepository == null)
                {
                    accountingDocInfoRepository = new GenericRepository<AccountingDocInfo>(context);
                }
                return accountingDocInfoRepository;
            }
        }

        private GenericRepository<AccountingSettings> accountingSettingsRepository;
        public GenericRepository<AccountingSettings> AccountingSettingsRepository
        {
            get
            {
                if (accountingSettingsRepository == null)
                {
                    accountingSettingsRepository = new GenericRepository<AccountingSettings>(context);
                }
                return accountingSettingsRepository;
            }
        }

        private GenericRepository<AccountingSettingsDeductionDeal> accountingSettingsDeductionDealRepository;
        public GenericRepository<AccountingSettingsDeductionDeal> AccountingSettingsDeductionDealRepository
        {
            get
            {
                if (accountingSettingsDeductionDealRepository == null)
                {
                    accountingSettingsDeductionDealRepository = new GenericRepository<AccountingSettingsDeductionDeal>(context);
                }
                return accountingSettingsDeductionDealRepository;
            }
        }

        private GenericRepository<AccountingSettingsLegalFactor> accountingSettingsLegalFactorRepository;
        public GenericRepository<AccountingSettingsLegalFactor> AccountingSettingsLegalFactorRepository
        {
            get
            {
                if (accountingSettingsLegalFactorRepository == null)
                {
                    accountingSettingsLegalFactorRepository = new GenericRepository<AccountingSettingsLegalFactor>(context);
                }
                return accountingSettingsLegalFactorRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<TypeManagement> typeManagementRepository;
        public GenericRepository<TypeManagement> TypeManagementRepository
        {
            get
            {
                if (typeManagementRepository == null)
                {
                    typeManagementRepository = new GenericRepository<TypeManagement>(context);
                }
                return typeManagementRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

        private GenericRepository<DBLogs> dBLogsRepository;
        public GenericRepository<DBLogs> DBLogsRepository
        {
            get
            {
                if (dBLogsRepository == null)
                {
                    dBLogsRepository = new GenericRepository<DBLogs>(context);
                }
                return dBLogsRepository;
            }
        }

        private GenericRepository<SecurityObjects> securityObjectsRepository;
        public GenericRepository<SecurityObjects> SecurityObjectsRepository
        {
            get
            {
                if (securityObjectsRepository == null)
                {
                    securityObjectsRepository = new GenericRepository<SecurityObjects>(context);
                }
                return securityObjectsRepository;
            }
        }

        private GenericRepository<Permissions> permissionsRepository;
        public GenericRepository<Permissions> PermissionsRepository
        {
            get
            {
                if (permissionsRepository == null)
                {
                    permissionsRepository = new GenericRepository<Permissions>(context);
                }
                return permissionsRepository;
            }
        }

        //xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx

    
        public int Save(string UserID)
        {
            context.UserId = UserID;
            int result = context.SaveChanges();
            return result;
        }

        public virtual void ExecuteQuery(string Query)
        {
            context.Database.ExecuteSqlCommand(Query, new object[0]);
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
