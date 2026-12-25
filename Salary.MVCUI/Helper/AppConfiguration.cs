using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Salary.MVCUI
{
    public class AppConfiguration
    {
        public static string UserSessionName = "User";
        public static string UserLoginSessionName = "UserLogin";

        public static string UserLoginIDCookieName = "L1";
        public static string UserTimeZoneCookieName = "L2";
        public static string UserTimeLocationCookieName = "L3";
        public static string UserScreenSizeCookieName = "L4";

        public static int LoginCookieLifeTimeByDay = 7;

        public static string ModuleId = "9004";

    }
}