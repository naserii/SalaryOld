using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Messages;
using Salary.Bussiness;
using Salary.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Salary.MVCUI.Controllers
{
    public class JobsTypeController : Controller
    {
        // GET: JobsType
        public ActionResult Index()
        {

            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<JobsType> lst = new List<JobsType>();
            JobsTypeBL helper = new JobsTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<JobsType> lst = new List<JobsType>();
            JobsTypeBL helper = new JobsTypeBL();
            lst = helper.Select();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        [HttpPost]
        public ActionResult Create(JobsType entity)
        {

            if (ModelState.IsValid)
            {
                JobsTypeBL helper = new JobsTypeBL();
                Messages.Response result = new Messages.Response();
                result = helper.Insert(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show(result.Message, result.MessageType);

            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(JobsType entity)
        {
            if (ModelState.IsValid)
            {
                JobsTypeBL helper = new JobsTypeBL();
                Messages.Response result = new Messages.Response();
                result = helper.Update(entity, UserLoginUtility.GetUserID());
                return MessageBox.Show(result.Message, result.MessageType);
            }
            else
            {
                //مقدار ورودی اشتباه
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }
        public ActionResult Destroy(JobsType entity)
        {
            JobsTypeBL helper = new JobsTypeBL();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(entity.ID, UserLoginUtility.GetUserID());
            return MessageBox.Show(result.Message, result.MessageType);
        }

        public ActionResult ImportExcel()
        {
            return View();
        }

        public ActionResult ExcelImport()
        {
            string[] Keys = Request.Files.AllKeys;

            string Html = "";

            for (int i = 0; i < Keys.Length; i++)
            {
                //Insert Attachments
                if (Keys[i] == "JobsTypeExcelImport")
                {
                    #region Save Excel File

                    HttpPostedFileBase file = Request.Files[i];
                    string Path = Server.MapPath("~/Content/ExcelFiles");
                    string Name = DateTime.Now.Ticks.ToString();
                    string Format = System.IO.Path.GetExtension(file.FileName).ToLower();
                    string FileAddress = Path + "/" + Name + Format;
                    file.SaveAs(FileAddress);

                    #endregion


                    string mConnString = "";

                    switch (System.IO.Path.GetExtension(FileAddress).ToLower())
                    {
                        case ".xlsx":
                            mConnString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"", FileAddress);
                            break;
                        case ".xls":
                            mConnString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"", FileAddress);
                            break;
                    }

                    OleDbConnection Execlconn = new OleDbConnection(mConnString);

                    try
                    {
                        Bussiness.JobsTypeBL helper = new Bussiness.JobsTypeBL();
                        List<Model.JobsType> lst_main = helper.Select();
                        List<Model.JobsType> lst_new = new List<Model.JobsType>();

                        //-----------------------------------------------------------------------------------------------------

                        Execlconn.Open();

                        System.Data.DataTable dt = Execlconn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                        if (dt.Rows.Count > 0)
                        {
                            string Query = "Select * FROM [" + dt.Rows[0]["TABLE_NAME"].ToString() + "]";
                            OleDbCommand Ecom = new OleDbCommand(Query, Execlconn);

                            OleDbDataAdapter oda = new OleDbDataAdapter(Query, Execlconn);
                            DataSet ds = new DataSet();
                            oda.Fill(ds);
                            System.Data.DataTable Exceldt = ds.Tables[0];

                            Execlconn.Close();

                            //-----------------------------------------------------------------------------------------------------
                            Html += "<tr class='Header'><td>ردیف</td><td>عنوان</td><td>کد</td><td>وضعیت</td></tr>";

                            bool IsValid = true;

                            for (int j = 0; j < Exceldt.Rows.Count; j++)
                            {
                                DataRow Row = Exceldt.Rows[j];

                                string Title = Row[0].ToString();
                                string Code = Row[1].ToString();
                                bool IsValidClass = true;
                                string ClassMsg = "";

                                if (Title == "")
                                {
                                    IsValidClass = IsValid = false;
                                    ClassMsg += "عنوان کلاس را وارد کنید ";
                                }

                                if (Code == "")
                                {
                                    IsValidClass = IsValid = false;
                                    ClassMsg += "کد کلاس را وارد کنید ";
                                }

                                if (lst_new.Any(q => q.Title == Title) || lst_main.Any(q => q.Title == Title))
                                {
                                    IsValidClass = IsValid = false;
                                    ClassMsg += "این عنوان قبلا استفاده شده است ";
                                }

                                if (lst_new.Any(q => q.JobCode == Code) || lst_main.Any(q => q.JobCode == Code))
                                {
                                    IsValidClass = IsValid = false;
                                    ClassMsg += "این کد قبلا استفاده شده است ";
                                }

                                Model.JobsType JobsType_new = new Model.JobsType()
                                {
                                    JobCode = Code,
                                    Title = Title,
                                    CreateDate = DateTime.Now,
                                    CreateUserID = UserLoginUtility.GetUserID(),
                                    LastUpdateDate = DateTime.Now,
                                    LastUpdateUserID = UserLoginUtility.GetUserID()
                                };

                                lst_new.Add(JobsType_new);

                                Html += GetHtml(j + 1, IsValidClass, JobsType_new.Title, JobsType_new.JobCode, ClassMsg);

                            }


                            if (IsValid)
                            {
                                helper.Insert2(lst_new, UserLoginUtility.GetUserIDString());
                            }

                            Html = "<table style='width:100%;'>" + Html + "</table>";
                            return Content(Html);
                        }
                        else
                        {
                            Html = "<tr><td style='background-color:red;'>فایل اکسل فاقد داده مورد نیاز است</td></tr>";
                            Html = "<table style='width:100%;'>" + Html + "</table>";
                            return Content(Html);
                        }
                    }
                    catch (Exception c)
                    {
                        Html = "<tr><td style='background-color:red;'>" + c.Message + "</td></tr>";
                        Html = "<table style='width:100%;'>" + Html + "</table>";
                        return Content(Html);
                    }
                    finally
                    {
                        Execlconn.Close();
                    }
                }
            }


            Html = "<tr><td style='background-color:red;'>فایل مورد نظر را بارگذاری کنید</td></tr>";
            Html = "<table style='width:100%;'>" + Html + "</table>";
            return Content(Html);
        }

        public string GetHtml(int rownumber, bool success, string Title, string Code, string ErrorMessage)
        {
            string Html = "";

            if (success)
            {
                Html += "<tr class='Success'>" +
                            " <td>" + rownumber.ToString() + "</td> " +
                            " <td>" + Title + "</td> " +
                            " <td>" + Code + "</td> " +
                            " <td>" + ErrorMessage + "</td> " +
                        " </tr>";
            }
            else
            {
                Html += "<tr class='Fail'>" +
                            " <td>" + rownumber.ToString() + "</td> " +
                            " <td>" + Title + "</td> " +
                            " <td>" + Code + "</td> " +
                            " <td>" + ErrorMessage + "</td> " +
                        " </tr>";
            }
            return Html;
        }


    }
}