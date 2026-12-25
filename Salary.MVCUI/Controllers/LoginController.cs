using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Messages;


namespace Salary.MVCUI.Controllers
{
    public class LoginController : Controller
    {

        // GET: /Login/
        public ActionResult Index()
        {
            UserLoginUtility.Exit();
            return View();
        }

        [HttpPost]
        public ActionResult Authenticate(string userName, string password)
        {
            Response res = new Response();

            try
            {
                UserViewModel model = new UserViewModel();
                UserWebAPIHelper helper = new UserWebAPIHelper();

                userName = Hico.Common.Security.RSAAlg.RSAEncrypt(userName);
                password = Hico.Common.Security.RSAAlg.RSAEncrypt(password);

                model = helper.Authenticate(userName, password);
                var msg = string.Empty;

                if (model != null && model.ID > 0)
                {
                    UserLoginsWebAPIHelper ul_helper = new UserLoginsWebAPIHelper();
                    UserLoginsViewModel ul = UserLoginUtility.GetInfo(model.ID);

                    ul = ul_helper.Insert(ul, model.ID.ToString(), AppConfiguration.ModuleId);

                    if (ul.ID != null && ul != null)
                    {
                        UserLoginUtility.SaveID(ul);
                        Session[AppConfiguration.UserSessionName] = model;
                        Session[AppConfiguration.UserLoginSessionName] = ul;
                        res.MessageType = MessageType.Success;
                    }
                    else
                    {
                        res.MessageType = MessageType.Error;
                    }
                }
                else
                {
                    res.MessageType = MessageType.Error;
                }
            }
            catch (Exception ex)
            {
                res.MessageType = MessageType.Error;
            }

            return Json(res, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SSO(string Token)
        {
            try
            {
                List<string> lst = Hico.Common.Security.RSAAlg.RSADecrypt(Token.Replace(" ", "+")).Split(';').ToList();
                int UserID = Convert.ToInt32(lst[0]);
                string timezone = lst[1];
                string timelocation = lst[2];
                string screensize = lst[3];

                UserLoginUtility.SaveInfo(timezone, timelocation, screensize);

                UserViewModel model = new UserViewModel();
                UserWebAPIHelper helper = new UserWebAPIHelper();

                model = helper.SelectByID(UserID);
                var msg = string.Empty;

                if (model != null && model.ID > 0)
                {
                    UserLoginsWebAPIHelper ul_helper = new UserLoginsWebAPIHelper();
                    UserLoginsViewModel ul = UserLoginUtility.GetInfo(model.ID);

                    ul = ul_helper.Insert(ul, model.ID.ToString(), AppConfiguration.ModuleId);

                    if (ul.ID != null && ul != null)
                    {
                        UserLoginUtility.SaveID(ul);
                        Session[AppConfiguration.UserSessionName] = model;
                        Session[AppConfiguration.UserLoginSessionName] = ul;
                        ViewData["SSO_Status"] = true;
                    }
                    else
                    {
                        ViewData["SSO_Status"] = false;
                    }
                }
                else
                {
                    ViewData["SSO_Status"] = false;
                }
            }
            catch (Exception ex)
            {
                ViewData["SSO_Status"] = false;
            }

            return View();

        }

        [HttpPost]
        public ActionResult SaveInfo(string timezone, string timelocation, string screensize)
        {
            UserLoginUtility.SaveInfo(timezone, timelocation, screensize);
            return Content("");
        }
    }

}