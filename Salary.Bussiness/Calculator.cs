using Microsoft.CSharp;
using Salary.Model;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Bussiness
{
    public class Calculator
    {
        public static string RenderCode(int Year, int Month, int PersonnelID , string Code)
        {

            StaffingRullingBL sr_helper = new StaffingRullingBL();
            StaffingRulling sr = sr_helper.SelectByPersonnelID(PersonnelID);

            StaffingRullDetailBL srd_helper = new StaffingRullDetailBL();
            List<StaffingRullDetail> lst_srd = srd_helper.Select(sr.ID);

            LegalFactorBL lf_helper = new LegalFactorBL();
            List<LegalFactor> lst_lfs = lf_helper.Select();

            RulingFactorBL rf_helper = new RulingFactorBL();
            List<RulingFactor> lst_rfs = rf_helper.Select();

            FunctionalFactorBL ff_helper = new FunctionalFactorBL();
            List<FunctionalFactor> lst_ffs = ff_helper.Select();

            EmploymentSentenceBL es_helper = new EmploymentSentenceBL();
            RecordFunctionBL ref_helper = new RecordFunctionBL();

            //عوامل حکمی
            foreach (var rf in lst_rfs)
            {
                string Pattern = "#=RulingFactor:" + rf.ID.ToString() + "#";
                if (Code.Contains(Pattern))
                {
                    long Price = 0;
                    if (lst_srd.Any(q => q.RulingFactorID == rf.ID))
                    {
                        Price = lst_srd.Where(q => q.RulingFactorID == rf.ID).First().Amount;
                    }
                    Code = Code.Replace(Pattern, Price.ToString());
                }
            }

            //عوامل حقوقی
            foreach (var lf in lst_lfs)
            {
                string Pattern = "#=LegalFactor:" + lf.ID.ToString() + "#";
                if (Code.Contains(Pattern))
                {
                    long Price = 0;
                    try
                    {
                        Price = es_helper.Calculate(Year, Month, PersonnelID, lf.ID);
                    }
                    catch (Exception ex)
                    {
                        Price = 0;
                    }
                    Code = Code.Replace(Pattern, Price.ToString());
                }
            }

            //عوامل کارکردی
            foreach (var ff in lst_ffs)
            {
                string Pattern = "#=FunctionalFactor:" + ff.ID.ToString() + "#";
                if (Code.Contains(Pattern))
                {
                    long Price = 0;
                    try
                    {
                        Price = ref_helper.Sum(PersonnelID, Year, Month, ff.ID);
                    }
                    catch (Exception ex)
                    {
                        Price = 0;
                    }
                    Code = Code.Replace(Pattern, Price.ToString());
                }
            }

            string FinalCode = Code;

            return FinalCode;
        }

        public static long Calculate(string Code)
        {
            long res = 0;
            Code = Code.Replace("long x =", "double x =");
            string finalCode = @"
                using System;

                namespace MyNameSpace
                {                
                    public class CalculateSalary
                    {                
                        public static double Calculate()
                        {
                            " + Code + @"
                            return x;
                        }
                    }
                }
            ";

            try
            {
                CSharpCodeProvider provider = new CSharpCodeProvider();
                CompilerParameters Parameters = new CompilerParameters();
                Parameters.GenerateInMemory = true;
                Parameters.ReferencedAssemblies.Add("System.dll");

                CompilerResults results = provider.CompileAssemblyFromSource(Parameters, finalCode);

                Type binaryFunction = results.CompiledAssembly.GetType("MyNameSpace.CalculateSalary");
                MethodInfo mi = binaryFunction.GetMethod("Calculate");

                res = Convert.ToInt64(mi.Invoke(null, null));
            }
            catch (Exception ex)
            {
                res = 0;
            }

            return res;
        }

    }
}
