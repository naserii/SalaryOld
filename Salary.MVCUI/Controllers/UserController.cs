using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<UserViewModel> lst = new List<UserViewModel>();
            UserWebAPIHelper helper = new UserWebAPIHelper();
            lst = helper.Select2();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<UserViewModel> lst = new List<UserViewModel>();
            UserWebAPIHelper helper = new UserWebAPIHelper();
            lst = helper.Select2();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(UserViewModel entity)
        {
            UserWebAPIHelper helper = new UserWebAPIHelper();
            Messages.Response result = new Messages.Response();


            if (entity.Type == 2)
            {
                string NaturalPersonID2 = Request["NaturalPersonID2"];
                entity.NaturalPersonID = Convert.ToInt32(NaturalPersonID2);
            }

            if (entity.NaturalPersonID == 0)
            {
                return MessageBox.Show("شخص حقیقی را انتخاب کنید", MessageType.Warning);
            }

            if (entity.Pass != entity.RePass)
            {
                return MessageBox.Show("کلمه عبور بایستی با تکرار آن برابر باشد", MessageType.Error);
            }

            if (ModelState.IsValid)
            {
                entity.Pass = Hico.Common.Security.RSAAlg.RSAEncrypt(entity.Pass);
                entity.Password = new byte[1];

                entity.UserID = -1;
                entity.CreateDate = DateTime.Now;
                if (!string.IsNullOrEmpty(Request["Mojule"]))
                    entity.Mojule = Request["Mojule"].ToString();
                else
                    entity.Mojule = "";

                UserViewModel user = helper.Insert(entity, UserLoginUtility.GetUserIDString());

                if (user != null)
                {
                    if (user.ID != 0)
                    {
                        //Insert Permessions
                        string Permissions = Request["Permissions"];

                        PermissionWebAPIHelper P_helper = new PermissionWebAPIHelper();
                        P_helper.Insert(Permissions, entity.ID, UserLoginUtility.GetUserIDString());

                        string ResetForm = "ResetForm();";
                        return MessageBox.Show2("عملیات با موفقیت انجام شد", MessageType.Success, ResetForm);

                    }
                    else
                    {
                        return MessageBox.Show("عملیات با شکست مواجه شد", MessageType.Error);
                    }
                }
                else
                {
                    return MessageBox.Show("نام کاربری بایستی یکتا باشد", MessageType.Warning);
                }
            }
            else
            {
                return MessageBox.Show(ModelState.GetErrors(), MessageType.Error);
            }
        }

        public ActionResult Update(int? ID)
        {
            if (ID == null) return View("Index");

            UserWebAPIHelper Helper = new UserWebAPIHelper();
            UserViewModel User = Helper.SelectByID((int)ID);
            OrganizationPositionWebAPIHelper OP_Helper = new OrganizationPositionWebAPIHelper();
            List<OrganizationPositionViewModel> lst = OP_Helper.Select(User.NaturalPersonID);
            User.OrganizationRoleID = lst[0].OrganizationRoleID;

            OrganizationRoleWebAPIHelper OR_Helper = new OrganizationRoleWebAPIHelper();
            OrganizationRoleViewModel2 organizationRole = OR_Helper.SelectByID(lst[0].OrganizationRoleID);
            User.OrganizationChartID = organizationRole.OrganizationChartID;

            PermissionWebAPIHelper p_helper = new PermissionWebAPIHelper();
            string Permissions = string.Join(",", p_helper.Select(User.ID).Select(q => q.ObjectID.ToString()).ToArray());

            ViewData["Permissions"] = Permissions;

            if (User.ID != 0)
            {
                return View("Update", User);
            }
            ViewBag.Message = "شخص مورد نظر یافت نشد";
            return View("Index");
        }

        public ActionResult Permissions(int? ID)
        {
            if (ID == null) return View("Index");

            UserWebAPIHelper Helper = new UserWebAPIHelper();
            UserViewModel User = Helper.SelectByID((int)ID);

            OrganizationPositionWebAPIHelper OP_Helper = new OrganizationPositionWebAPIHelper();
            List<OrganizationPositionViewModel> lst = OP_Helper.Select(User.NaturalPersonID);
            User.OrganizationRoleID = lst[0].OrganizationRoleID;

            OrganizationRoleWebAPIHelper OR_Helper = new OrganizationRoleWebAPIHelper();
            OrganizationRoleViewModel2 organizationRole = OR_Helper.SelectByID(lst[0].OrganizationRoleID);
            User.OrganizationChartID = organizationRole.OrganizationChartID;

            Bussiness.PermissionsBL p_helper = new Bussiness.PermissionsBL();
            string Permissions = string.Join(",", p_helper.Select(User.ID).Select(q => q.ObjectID.ToString()).ToArray());

            ViewData["Permissions"] = Permissions;

            if (User.ID != 0)
            {
                return View("Permissions", User);
            }
            ViewBag.Message = "شخص مورد نظر یافت نشد";
            return View("Index");
        }

        [HttpPost]
        public ActionResult Update(int ID)
        {
            Messages.Response result = new Messages.Response();

            //Insert Permessions                        
            string Permissions = Request["Permissions"];

            Bussiness.PermissionsBL P_helper = new Bussiness.PermissionsBL();
            result = P_helper.Insert(Permissions, ID, UserLoginUtility.GetUserIDString());

            return MessageBox.Show2(result.Message, result.MessageType, "");

        }

        public ActionResult Destroy(int ID)
        {

            UserWebAPIHelper helper = new UserWebAPIHelper();
            Messages.Response result = new Messages.Response();
            result = helper.Delete(ID.ToString(), UserLoginUtility.GetUserIDString());
            if (result.MessageType == Messages.MessageType.Success)
            {
                return MessageBox.Show2(result.Message, MessageType.Success, "", true);
            }
            else
            {
                return MessageBox.Show2(result.Message, MessageType.Warning, "", true);
            }
        }


    }
}