using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Salary.MVCUI.Helper
{
    public class Cookie
    {
        public static void ADD(string Name, string Value, int ExpireDay)
        {
            HttpCookie CK = new HttpCookie(Name);
            CK.Value = Value;
            CK.Expires = DateTime.Now.AddDays(ExpireDay);
            HttpContext.Current.Response.Cookies.Add(CK);
        }

        public static string Get(string Name)
        {
            if (HttpContext.Current.Request.Cookies.Get(Name) != null)
                return HttpContext.Current.Request.Cookies.Get(Name).Value;
            else
                return "";
        }

        public static bool Check(string Name)
        {
            if (HttpContext.Current.Request.Cookies.Get(Name) != null)
                return true;
            else
                return false;
        }

        public static void Del(string Name)
        {
            HttpContext.Current.Request.Cookies.Remove(Name);
        }
    }
}