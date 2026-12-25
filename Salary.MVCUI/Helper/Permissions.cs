using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI
{


    public class Permissions : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)//1
        {
            bool IsValid = true;
            string Controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            string Action = filterContext.ActionDescriptor.ActionName;
            List<string> NonePermissionControllers = new List<string>();
            NonePermissionControllers.Add("Login");
            NonePermissionControllers.Add("AccessDenied");
            NonePermissionControllers.Add("Home");

            List<string> PermissionableActions = new List<string>();
            PermissionableActions.Add("Index");
            PermissionableActions.Add("Create");
            PermissionableActions.Add("Update");
            PermissionableActions.Add("Destroy");

            if (!NonePermissionControllers.Any(q => q == Controller) && PermissionableActions.Any(q => q == Action))
            {
                if (UserLoginUtility.UserIsAdmin() == false)
                {
                    IsValid = PermissionsUtility.UserHasPermission(Controller, Action);
                }
            }


            if (IsValid == false)
            {
                filterContext.Result = new HttpUnauthorizedResult("Access Is Denied");
                filterContext.HttpContext.Response.Redirect("~/AccessDenied");
            }
            else
            {
                base.OnActionExecuting(filterContext);
            }
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)//2
        {

            base.OnActionExecuted(filterContext);
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)//3
        {
            base.OnResultExecuting(filterContext);
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)//4
        {

            base.OnResultExecuted(filterContext);
        }
    }

    public class PermissionsUtility
    {
        public static bool UserHasPermission(string Controller, string Action)
        {
            bool Res = false;
            if (UserLoginUtility.UserIsAdmin())
            {
                Res = true;
                return Res;
            }

            try
            {
                Bussiness.SecurityObjectsBL SO_Helper = new Bussiness.SecurityObjectsBL();
                Model.SecurityObjects Obj = SO_Helper.Select(Controller, Action, "PET");

                Bussiness.PermissionsBL Helper = new Bussiness.PermissionsBL();
                Model.Permissions permission = Helper.Select(UserLoginUtility.GetUserID(), Obj.ID);
                if (permission.ObjectID == Obj.ID)
                    Res = true;
            }
            catch (Exception)
            {
                Res = false;
            }

            Res = true;
            return Res;
        }

        public static string UserHasPermissionForGridAdd(string Controller, string Action)
        {
            string Res = "hidden";
            if (UserLoginUtility.UserIsAdmin())
            {
                Res = "";
                return Res;
            }

            try
            {
                Bussiness.SecurityObjectsBL SO_Helper = new Bussiness.SecurityObjectsBL();
                Model.SecurityObjects Obj = SO_Helper.Select(Controller, Action, "PET");
                Bussiness.PermissionsBL Helper = new Bussiness.PermissionsBL();
                Model.Permissions permission = Helper.Select(UserLoginUtility.GetUserID(), Obj.ID);
                if (permission.ObjectID == Obj.ID)
                    Res = "";

            }
            catch (Exception)
            {
                Res = "hidden";
            }

            return Res;
        }
    }

}