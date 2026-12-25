{(IIF(DataSource1.DailyOperation != 0,"تعداد روزهای کارکرد"+"\n",""))}
{(IIF(DataSource1.DailyWage != 0,"دستمزد روزانه"+"\n",""))}
{(IIF(DataSource1.Absence != 0,"غیبت"+"\n",""))}
{(IIF(DataSource1.OvertimeWorkingStr != "00:00","ساعت اضافه کار عادی"+"\n",""))}
{(IIF(DataSource1.WorkingHolidaysStr != "00:00","ساعت تعطیل کاری"+"\n",""))}
{(IIF(DataSource1.MissionInDay != 0,"ماموریت"+"\n",""))}
{(IIF(DataSource1.ShiftWorking != 0,"نوبتکاری"+"\n",""))}
{(IIF(DataSource1.HourlyLeaveStr != "00:00","مرخصی ساعتی"+"\n",""))}
{(IIF(DataSource1.DailyLeave != 0,"مرخصی روزانه"+"\n",""))}
{(IIF(DataSource1.SickLeave != 0,"مرخصی استعلاجی"+"\n",""))}
{(IIF(DataSource1.WorkingFridaysInDay != 0,"جمعه کاری"+"\n",""))}


{(IIF(DataSource1.DailyOperation != 0,Format("{0:#0.###}",DataSource1.DailyOperation)+"\n",""))}{(IIF(DataSource1.DailyWage != 0,Format("{0:N0}",DataSource1.DailyWage)+"\n",""))}{(IIF(DataSource1.Absence != 0,Format("{0:N0}",DataSource1.Absence)+"\n",""))}{(IIF(DataSource1.OvertimeWorkingStr != "00:00",DataSource1.OvertimeWorkingStr+"\n",""))}{(IIF(DataSource1.WorkingHolidaysStr != "00:00",DataSource1.WorkingHolidaysStr+"\n",""))}{(IIF(DataSource1.MissionInDay != 0,Format("{0:N0}",DataSource1.MissionInDay)+"\n",""))}{(IIF(DataSource1.ShiftWorking != 0,Format("{0:N0}",DataSource1.ShiftWorking)+"\n",""))}{(IIF(DataSource1.HourlyLeaveStr != "00:00",DataSource1.HourlyLeaveStr+"\n",""))}{(IIF(DataSource1.DailyLeave != 0,Format("{0:N0}",DataSource1.DailyLeave)+"\n",""))}{(IIF(DataSource1.SickLeave != 0,Format("{0:N0}",DataSource1.SickLeave)+"\n",""))}{(IIF(DataSource1.WorkingFridaysInDay != 0,Format("{0:N0}",DataSource1.WorkingFridaysInDay)+"\n",""))}



{"حقوق ماهانه"+"\n"}{(IIF(DataSource1.OvertimeWorkingPrice != 0,"مبلغ اضافه کاری"+"\n",""))}{(IIF(DataSource1.ShiftWorkingPrice != 0,"مبلغ نوبتکاری"+"\n",""))}{(IIF(DataSource1.MissionPrice != 0,"مبلغ ماموریت"+"\n",""))}{(IIF(DataSource1.GroceryAllowance != 0,"بن"+"\n",""))}{(IIF(DataSource1.HousingAllowance != 0,"حق مسکن"+"\n",""))}{(IIF(DataSource1.ChildrenAllowance != 0,"حق اولاد"+"\n",""))}{(IIF(DataSource1.WorkingFridaysPrice != 0,"مبلغ جمعه کاری"+"\n",""))}{(IIF(DataSource1.WorkingHolidaysPrice != 0,"مبلغ تعطیل کاری"+"\n",""))}{(IIF(DataSource1.Benefit1 != 0,{Benefit1Title}+"\n",""))}{(IIF(DataSource1.Benefit2 != 0,{Benefit2Title}+"\n",""))}{(IIF(DataSource1.Benefit3 != 0,{Benefit3Title}+"\n",""))}{(IIF(DataSource1.Benefit4 != 0,{Benefit4Title}+"\n",""))}{(IIF(DataSource1.Benefit5 != 0,{Benefit5Title}+"\n",""))}{(IIF(DataSource1.Benefit6 != 0,{Benefit6Title}+"\n",""))}{(IIF(DataSource1.Benefit7 != 0,{Benefit7Title}+"\n",""))}{(IIF(DataSource1.Benefit8 != 0,{Benefit8Title}+"\n",""))}{(IIF(DataSource1.Benefit9 != 0,{Benefit9Title}+"\n",""))}{(IIF(DataSource1.Benefit10 != 0,{Benefit10Title}+"\n",""))}
{Format("{0:N0}",DataSource1.TotalGrossPayable)+"\n"}{(IIF(DataSource1.OvertimeWorkingPrice != 0,Format("{0:N0}",DataSource1.OvertimeWorkingPrice)+"\n",""))}{(IIF(DataSource1.ShiftWorkingPrice != 0,Format("{0:N0}",DataSource1.ShiftWorkingPrice)+"\n",""))}{(IIF(DataSource1.MissionPrice != 0,Format("{0:N0}",DataSource1.MissionPrice)+"\n",""))}{(IIF(DataSource1.GroceryAllowance != 0,Format("{0:N0}",DataSource1.GroceryAllowance)+"\n",""))}{(IIF(DataSource1.HousingAllowance != 0,Format("{0:N0}",DataSource1.HousingAllowance)+"\n",""))}{(IIF(DataSource1.ChildrenAllowance != 0,Format("{0:N0}",DataSource1.ChildrenAllowance)+"\n",""))}{(IIF(DataSource1.WorkingFridaysPrice != 0,Format("{0:N0}",DataSource1.WorkingFridaysPrice)+"\n",""))}{(IIF(DataSource1.WorkingHolidaysPrice != 0,Format("{0:N0}",DataSource1.WorkingHolidaysPrice)+"\n",""))}{(IIF(DataSource1.Benefit1 != 0,Format("{0:N0}",DataSource1.Benefit1)+"\n",""))}{(IIF(DataSource1.Benefit2 != 0,Format("{0:N0}",DataSource1.Benefit2)+"\n",""))}{(IIF(DataSource1.Benefit3 != 0,Format("{0:N0}",DataSource1.Benefit3)+"\n",""))}{(IIF(DataSource1.Benefit4 != 0,Format("{0:N0}",DataSource1.Benefit4)+"\n",""))}{(IIF(DataSource1.Benefit5 != 0,Format("{0:N0}",DataSource1.Benefit5)+"\n",""))}{(IIF(DataSource1.Benefit6 != 0,Format("{0:N0}",DataSource1.Benefit6)+"\n",""))}{(IIF(DataSource1.Benefit7 != 0,Format("{0:N0}",DataSource1.Benefit7)+"\n",""))}{(IIF(DataSource1.Benefit8 != 0,Format("{0:N0}",DataSource1.Benefit8)+"\n",""))}{(IIF(DataSource1.Benefit9 != 0,Format("{0:N0}",DataSource1.Benefit9)+"\n",""))}{(IIF(DataSource1.Benefit10 != 0,Format("{0:N0}",DataSource1.Benefit10)+"\n",""))}




SELECT Id,
       PersonnelContractId,
       DateofIssue,
       MonthId,
       EmployerId,
       PersonnelId,
       DailyWage,
       HourlyWage,
       DailyOperation,
       HourlyOperation,
       LeaveOperation,
       HourlyLeave,
       DailyLeave,
       SickLeave,
       ShiftWorking,
       ShiftWorkingPrice,
       ShiftWorkingCoefficient,
       InsuranceWage,
       Absence,
       OvertimeWorking,
       OvertimeWorkingPrice,
       WorkingHolidays,
       WorkingHolidaysPrice,
       WorkingFridaysInDay,
       WorkingFridaysPrice,
       MissionInDay,
       MissionPrice,
       GroceryAllowance,
       ChildrenAllowance,
       HousingAllowance,
       Anual,
       Gift,
       Tax,
       CreatorUserId,
       Created,
       LastUpdateDate,
       UpdaterUserId,
       IsConfirm,
       ConfirmerUserId,
       TotalOvertimeWorkingPrice,
       Benefit1,
       Benefit2,
       Benefit3,
       Benefit4,
       Benefit5,
       Benefit6,
       Benefit7,
       Benefit8,
       Benefit9,
       Benefit10,
       Deduction1,
       Deduction2,
       Deduction3,
       Deduction4,
       Deduction5,
       Deduction6,
       Deduction7,
       Deduction8,
       Deduction9,
       Deduction10,
       TotalGrossPayable,
       TotalDeductions,
       NetPayable,
       NetPayableInWords,
       Description,
       InsuranceTotalGrossPayable,
       InsuranceNetPayable,
       InsuranceNetPayableInWords,
       FiscalYearId,
       InsuredShare,
       EmployerShare,
       UnemploymentInsurance,
       LoanPrice,
       PrepaymentPrice,
       FromDate,
       ToDate,
       LeaveDebt,
       AnualBase FROM dbo.Salaries
