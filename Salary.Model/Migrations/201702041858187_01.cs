namespace Salary.Model.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _01 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DeducationDeal",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        PersonnelID = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 250),
                        TotalPrice = c.Int(nullable: false),
                        NumberOfInstallments = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.DeducationDealDetail",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        DeducationDealID = c.Int(nullable: false),
                        InstallmentNumber = c.Int(nullable: false),
                        Amount = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.DeducationDeal", t => t.DeducationDealID)
                .Index(t => t.DeducationDealID);
            
            CreateTable(
                "dbo.DeducationDealType",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.EmploymentSentence",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        HairTypeID = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.HairTypes", t => t.HairTypeID)
                .Index(t => t.HairTypeID);
            
            CreateTable(
                "dbo.HairTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.EmploymentSentenceDetails",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        EmploymentSentenceID = c.Int(nullable: false),
                        NatureID = c.Int(nullable: false),
                        LegalFactorID = c.Int(nullable: false),
                        Formula = c.String(),
                        CreateDate = c.DateTime(nullable: false),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false),
                        LastUpdateUserID = c.Int(nullable: false),
                        TypeManagement_ID = c.Int(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.EmploymentSentence", t => t.EmploymentSentenceID, cascadeDelete: true)
                .ForeignKey("dbo.LegalFactor", t => t.LegalFactorID, cascadeDelete: true)
                .ForeignKey("dbo.TypeManagement", t => t.TypeManagement_ID)
                .Index(t => t.EmploymentSentenceID)
                .Index(t => t.LegalFactorID)
                .Index(t => t.TypeManagement_ID);
            
            CreateTable(
                "dbo.LegalFactor",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        IsTaxable = c.Boolean(nullable: false),
                        IsInsuranceable = c.Boolean(nullable: false),
                        KindID = c.Int(nullable: false),
                        ContinutyID = c.Int(nullable: false),
                        CashItemID = c.Int(nullable: false),
                        NatureID = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.TypeManagement", t => t.ContinutyID)
                .Index(t => t.ContinutyID);
            
            CreateTable(
                "dbo.TypeManagement",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        RelatedTable = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.FunctionalFactor",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        Description = c.String(),
                        TypeID = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.TypeManagement", t => t.TypeID)
                .Index(t => t.TypeID);
            
            CreateTable(
                "dbo.InsuranceAccount",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        HairTypeID = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Formula = c.String(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.HairTypes", t => t.HairTypeID)
                .Index(t => t.HairTypeID);
            
            CreateTable(
                "dbo.JobsTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        JobCode = c.String(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.LeaveSetting",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Format = c.String(nullable: false),
                        FunctionalDay = c.Int(nullable: false),
                        DayFormat = c.Int(nullable: false),
                        FunctionalHM = c.Int(nullable: false),
                        ToAccumulate = c.Boolean(nullable: false),
                        UseMore = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.LogUser",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        State = c.String(),
                        TableName = c.String(),
                        TableNameFA = c.String(),
                        RecordID = c.String(),
                        ColumnName = c.String(),
                        ColumnNameFA = c.String(),
                        NewValue = c.String(),
                        OriginalValue = c.String(),
                        UserID = c.String(),
                        CreateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.PaymentOption",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        PayDeducationTitle = c.String(nullable: false, maxLength: 250),
                        OverPaymentTtile = c.String(nullable: false, maxLength: 250),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.PersonnelInsuranceOptions",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        PersonnelID = c.Int(nullable: false),
                        EffectiveDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        PersonnelInsuranceCont = c.Int(nullable: false),
                        EmployerInsuranceCont = c.Int(nullable: false),
                        UnemploymentInsuranceCont = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.PersonnelOptions",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        PersonnelID = c.Int(nullable: false),
                        DetailedCode = c.String(),
                        IsInsuranceable = c.Boolean(nullable: false),
                        IsTaxable = c.Boolean(nullable: false),
                        Housing = c.Int(nullable: false),
                        UseCar = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false),
                        LastUpdateUserID = c.Int(nullable: false),
                        TypeManagement_ID = c.Int(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.TypeManagement", t => t.TypeManagement_ID)
                .Index(t => t.TypeManagement_ID);
            
            CreateTable(
                "dbo.RecordFunction",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Year = c.Int(nullable: false),
                        Month = c.Int(nullable: false),
                        PersonnelID = c.Int(nullable: false),
                        OrganizationID = c.Int(nullable: false),
                        UnitID = c.Int(nullable: false),
                        PositionID = c.Int(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.RecordFunctionDetail",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        RecordFunctionID = c.Int(nullable: false),
                        FunctionalFactorID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.FunctionalFactor", t => t.FunctionalFactorID)
                .ForeignKey("dbo.RecordFunction", t => t.RecordFunctionID)
                .Index(t => t.RecordFunctionID)
                .Index(t => t.FunctionalFactorID);
            
            CreateTable(
                "dbo.RulingFactor",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.StaffingRullDetail",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StaffingRullingID = c.Int(nullable: false),
                        RulingFactorID = c.Int(nullable: false),
                        Amount = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.RulingFactor", t => t.RulingFactorID)
                .ForeignKey("dbo.StaffingRulling", t => t.StaffingRullingID)
                .Index(t => t.StaffingRullingID)
                .Index(t => t.RulingFactorID);
            
            CreateTable(
                "dbo.StaffingRulling",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        PersonnelID = c.Int(nullable: false),
                        HairTypeID = c.Int(nullable: false),
                        JobTypeID = c.Int(nullable: false),
                        CostCenterID = c.Int(nullable: false),
                        EffectiveDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        RegisterDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.HairTypes", t => t.HairTypeID)
                .ForeignKey("dbo.JobsTypes", t => t.JobTypeID)
                .Index(t => t.HairTypeID)
                .Index(t => t.JobTypeID);
            
            CreateTable(
                "dbo.TaxExemption",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 250),
                        Date = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        HaveFirst = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.TaxExemptionDetail",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TaxExemptionID = c.Int(nullable: false),
                        SalariesFrom = c.Int(nullable: false),
                        SalariesTo = c.Int(nullable: false),
                        AnnualSalary = c.Int(nullable: false),
                        SalaryAfterExemp = c.Int(nullable: false),
                        Rate = c.Int(nullable: false),
                        AnnualTax = c.Int(nullable: false),
                        MonthlyTax = c.Int(nullable: false),
                        Description = c.String(),
                        IsFirst = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        CreateUserID = c.Int(nullable: false),
                        LastUpdateDate = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        LastUpdateUserID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.TaxExemption", t => t.TaxExemptionID)
                .Index(t => t.TaxExemptionID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TaxExemptionDetail", "TaxExemptionID", "dbo.TaxExemption");
            DropForeignKey("dbo.StaffingRullDetail", "StaffingRullingID", "dbo.StaffingRulling");
            DropForeignKey("dbo.StaffingRulling", "JobTypeID", "dbo.JobsTypes");
            DropForeignKey("dbo.StaffingRulling", "HairTypeID", "dbo.HairTypes");
            DropForeignKey("dbo.StaffingRullDetail", "RulingFactorID", "dbo.RulingFactor");
            DropForeignKey("dbo.RecordFunctionDetail", "RecordFunctionID", "dbo.RecordFunction");
            DropForeignKey("dbo.RecordFunctionDetail", "FunctionalFactorID", "dbo.FunctionalFactor");
            DropForeignKey("dbo.PersonnelOptions", "TypeManagement_ID", "dbo.TypeManagement");
            DropForeignKey("dbo.InsuranceAccount", "HairTypeID", "dbo.HairTypes");
            DropForeignKey("dbo.FunctionalFactor", "TypeID", "dbo.TypeManagement");
            DropForeignKey("dbo.EmploymentSentenceDetails", "TypeManagement_ID", "dbo.TypeManagement");
            DropForeignKey("dbo.EmploymentSentenceDetails", "LegalFactorID", "dbo.LegalFactor");
            DropForeignKey("dbo.LegalFactor", "ContinutyID", "dbo.TypeManagement");
            DropForeignKey("dbo.EmploymentSentenceDetails", "EmploymentSentenceID", "dbo.EmploymentSentence");
            DropForeignKey("dbo.EmploymentSentence", "HairTypeID", "dbo.HairTypes");
            DropForeignKey("dbo.DeducationDealDetail", "DeducationDealID", "dbo.DeducationDeal");
            DropIndex("dbo.TaxExemptionDetail", new[] { "TaxExemptionID" });
            DropIndex("dbo.StaffingRulling", new[] { "JobTypeID" });
            DropIndex("dbo.StaffingRulling", new[] { "HairTypeID" });
            DropIndex("dbo.StaffingRullDetail", new[] { "RulingFactorID" });
            DropIndex("dbo.StaffingRullDetail", new[] { "StaffingRullingID" });
            DropIndex("dbo.RecordFunctionDetail", new[] { "FunctionalFactorID" });
            DropIndex("dbo.RecordFunctionDetail", new[] { "RecordFunctionID" });
            DropIndex("dbo.PersonnelOptions", new[] { "TypeManagement_ID" });
            DropIndex("dbo.InsuranceAccount", new[] { "HairTypeID" });
            DropIndex("dbo.FunctionalFactor", new[] { "TypeID" });
            DropIndex("dbo.LegalFactor", new[] { "ContinutyID" });
            DropIndex("dbo.EmploymentSentenceDetails", new[] { "TypeManagement_ID" });
            DropIndex("dbo.EmploymentSentenceDetails", new[] { "LegalFactorID" });
            DropIndex("dbo.EmploymentSentenceDetails", new[] { "EmploymentSentenceID" });
            DropIndex("dbo.EmploymentSentence", new[] { "HairTypeID" });
            DropIndex("dbo.DeducationDealDetail", new[] { "DeducationDealID" });
            DropTable("dbo.TaxExemptionDetail");
            DropTable("dbo.TaxExemption");
            DropTable("dbo.StaffingRulling");
            DropTable("dbo.StaffingRullDetail");
            DropTable("dbo.RulingFactor");
            DropTable("dbo.RecordFunctionDetail");
            DropTable("dbo.RecordFunction");
            DropTable("dbo.PersonnelOptions");
            DropTable("dbo.PersonnelInsuranceOptions");
            DropTable("dbo.PaymentOption");
            DropTable("dbo.LogUser");
            DropTable("dbo.LeaveSetting");
            DropTable("dbo.JobsTypes");
            DropTable("dbo.InsuranceAccount");
            DropTable("dbo.FunctionalFactor");
            DropTable("dbo.TypeManagement");
            DropTable("dbo.LegalFactor");
            DropTable("dbo.EmploymentSentenceDetails");
            DropTable("dbo.HairTypes");
            DropTable("dbo.EmploymentSentence");
            DropTable("dbo.DeducationDealType");
            DropTable("dbo.DeducationDealDetail");
            DropTable("dbo.DeducationDeal");
        }
    }
}
