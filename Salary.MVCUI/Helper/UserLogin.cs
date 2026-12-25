using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI
{
    public class UserLogin : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)//1
        {
            bool IsValid = true;
            string[] array = filterContext.Controller.ToString().Split('.');
            string Controller = array[3];
            string Action = filterContext.ActionDescriptor.ActionName;

            if (Controller != "LoginController")
            {
                if (HttpContext.Current.Session[AppConfiguration.UserSessionName] != null)
                {
                    try
                    {
                        UserViewModel user = HttpContext.Current.Session[AppConfiguration.UserSessionName] as UserViewModel;
                        UserLoginsViewModel userlogin = HttpContext.Current.Session[AppConfiguration.UserLoginSessionName] as UserLoginsViewModel;

                        UserLoginsWebAPIHelper ul_helper = new UserLoginsWebAPIHelper();
                        userlogin = ul_helper.SelectByID(userlogin.ID);

                        UserWebAPIHelper u_helper = new UserWebAPIHelper();
                        user = u_helper.SelectByID(userlogin.User_ID);

                        IsValid = UserLoginUtility.CheckInfo(userlogin);

                        UserLoginUtility.SaveID(userlogin);

                        HttpContext.Current.Session[AppConfiguration.UserSessionName] = user;
                        HttpContext.Current.Session[AppConfiguration.UserLoginSessionName] = userlogin;
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                    }
                }
                else
                {
                    if (Helper.Cookie.Check(AppConfiguration.UserLoginIDCookieName))
                    {
                        try
                        {
                            Guid UserLoginID = UserLoginUtility.GetID();

                            UserLoginsWebAPIHelper ul_helper = new UserLoginsWebAPIHelper();
                            UserLoginsViewModel userlogin = ul_helper.SelectByID(UserLoginID);

                            IsValid = UserLoginUtility.CheckInfo(userlogin);

                            UserWebAPIHelper u_helper = new UserWebAPIHelper();
                            UserViewModel user = u_helper.SelectByID(userlogin.User_ID);

                            UserLoginUtility.SaveID(userlogin);

                            HttpContext.Current.Session[AppConfiguration.UserSessionName] = user;
                            HttpContext.Current.Session[AppConfiguration.UserLoginSessionName] = userlogin;
                        }
                        catch (Exception ex)
                        {
                            IsValid = false;
                        }
                    }
                    else
                    {
                        IsValid = false;
                    }
                }
            }


            if (IsValid == false)
            {
                filterContext.Result = new HttpUnauthorizedResult("Session Is Dead!");
                filterContext.HttpContext.Response.Redirect("~/Login");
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

    public class UserLoginUtility
    {
        public static void Exit()
        {
            try
            {
                UserLoginsWebAPIHelper ul_helper = new UserLoginsWebAPIHelper();
                UserLoginsViewModel ul = ul_helper.SelectByID(UserLoginUtility.GetID());
                ul_helper.Delete(ul, UserLoginUtility.GetUserIDString());
            }
            catch (Exception ex)
            {
            }

            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
            Helper.Cookie.Del(AppConfiguration.UserLoginIDCookieName);
            Helper.Cookie.Del(AppConfiguration.UserTimeZoneCookieName);
            Helper.Cookie.Del(AppConfiguration.UserTimeLocationCookieName);
            Helper.Cookie.Del(AppConfiguration.UserScreenSizeCookieName);
        }

        public static int GetUserID()
        {
            return (HttpContext.Current.Session[AppConfiguration.UserSessionName] as UserViewModel).ID;
        }

        public static string GetUserIDString()
        {
            return (HttpContext.Current.Session[AppConfiguration.UserSessionName] as UserViewModel).ID.ToString();
        }

        public static UserViewModel GetUser()
        {
            return HttpContext.Current.Session[AppConfiguration.UserSessionName] as UserViewModel;
        }

        public static bool UserIsAdmin()
        {
            return (HttpContext.Current.Session[AppConfiguration.UserSessionName] as UserViewModel).Admin;
        }

        public static bool CheckInfo(UserLoginsViewModel UL)
        {
            try
            {
                string IPAddress = HttpContext.Current.Request.UserHostAddress;
                string BrowserName = HttpContext.Current.Request.Browser.Browser;
                string Platform = HttpContext.Current.Request.Browser.Platform;
                string BrowserVersion = HttpContext.Current.Request.Browser.Version;

                string TimeZone = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserTimeZoneCookieName));
                string TimeLocation = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserTimeLocationCookieName));
                string ScreenSize = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserScreenSizeCookieName));

                if (UL.IPAddress == IPAddress && UL.BrowserName == BrowserName && UL.Platform == Platform && UL.TimeZone == TimeZone && UL.TimeLocation == TimeLocation && UL.ScreenSize == ScreenSize)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static UserLoginsViewModel GetInfo(int User_ID)
        {
            UserLoginsViewModel ul = new UserLoginsViewModel();

            ul.IPAddress = HttpContext.Current.Request.UserHostAddress;
            ul.BrowserName = HttpContext.Current.Request.Browser.Browser;
            ul.Platform = HttpContext.Current.Request.Browser.Platform;
            ul.BrowserVersion = HttpContext.Current.Request.Browser.Version;

            ul.TimeZone = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserTimeZoneCookieName));
            ul.TimeLocation = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserTimeLocationCookieName));
            ul.ScreenSize = Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserScreenSizeCookieName));

            ul.User_ID = User_ID;

            return ul;

        }

        public static Guid GetID()
        {
            Guid ID = new Guid(Hico.Common.Security.RSAAlg.RSADecrypt(Helper.Cookie.Get(AppConfiguration.UserLoginIDCookieName)));
            return ID;
        }

        public static Guid GetUserLoginID()
        {
            return (HttpContext.Current.Session[AppConfiguration.UserLoginSessionName] as UserLoginsViewModel).ID;
        }

        public static string GetUserLoginIDString()
        {
            return (HttpContext.Current.Session[AppConfiguration.UserLoginSessionName] as UserLoginsViewModel).ID.ToString();
        }

        public static void SaveID(UserLoginsViewModel UL)
        {
            string ID = Hico.Common.Security.RSAAlg.RSAEncrypt(UL.ID.ToString());
            Helper.Cookie.ADD(AppConfiguration.UserLoginIDCookieName, ID, AppConfiguration.LoginCookieLifeTimeByDay);
        }

        public static void SaveInfo(string timezone, string timelocation, string screensize)
        {
            string tz = Hico.Common.Security.RSAAlg.RSAEncrypt(timezone);
            string tl = Hico.Common.Security.RSAAlg.RSAEncrypt(timelocation);
            string ss = Hico.Common.Security.RSAAlg.RSAEncrypt(screensize);

            Helper.Cookie.ADD(AppConfiguration.UserTimeZoneCookieName, tz, AppConfiguration.LoginCookieLifeTimeByDay);
            Helper.Cookie.ADD(AppConfiguration.UserTimeLocationCookieName, tl, AppConfiguration.LoginCookieLifeTimeByDay);
            Helper.Cookie.ADD(AppConfiguration.UserScreenSizeCookieName, ss, AppConfiguration.LoginCookieLifeTimeByDay);

            try
            {
                string UserLoginID = Hico.Common.Security.RSAAlg.RSAEncrypt(GetID().ToString());
                Helper.Cookie.ADD(AppConfiguration.UserLoginIDCookieName, UserLoginID, AppConfiguration.LoginCookieLifeTimeByDay);
            }
            catch (Exception ex)
            {
            }
        }

        public static string CreateSSOLinks()
        {
            string html = "";
            try
            {
                string UserID = GetUserIDString();
                string Token = "";

                UserLoginsViewModel ul = GetInfo(GetUserID());

                System.Collections.Specialized.NameValueCollection section = (System.Collections.Specialized.NameValueCollection)System.Configuration.ConfigurationManager.GetSection("SSOLinks");

                html += "<li class='treeview active'>";
                html += "<a href='#' ><i class='glyphicon glyphicon-file'></i><span>سامانه های دیگر</span><i class='fa fa-angle-left pull-left'></i></a>";
                html += "<ul class='treeview-menu'>";
                foreach (var Key in section.AllKeys)
                {
                    string Title = section[Key];

                    string Text = UserID + ";" + ul.TimeZone + ";" + ul.TimeLocation + ";" + ul.ScreenSize;
                    Token = Hico.Common.Security.RSAAlg.RSAEncrypt(Text);

                    string url = Key + "?Token=" + Token;

                    html += "<li><a href='" + url + "'><i class='fa fa-circle-o'></i>" + Title + "</a></li>";
                }
                html += "</ul>";
                html += "</li>";
            }
            catch (Exception ex)
            {
                html = "";
            }

            return html;
        }

    }

}