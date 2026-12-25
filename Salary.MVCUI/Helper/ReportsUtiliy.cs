using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Salary.MVCUI.Helper
{
    public class ReportsUtiliy
    {
        public static string GetReports()
        {
            string html = "";
            try
            {
                string CurrentController = HttpContext.Current.Request.RequestContext.RouteData.Values["controller"].ToString();

                Reports.ServiceLayer.ReportWebAPIHelper Report_helper = new Reports.ServiceLayer.ReportWebAPIHelper();
                List<Reports.ServiceLayer.ReportViewModel> lst_reports = Report_helper.Select(AppConfiguration.ModuleId, UserLoginUtility.GetUserIDString());

                if (CurrentController == "Reports")
                    html += "<li class='treeview active'>";
                else
                    html += "<li class='treeview'>";
                html += "<a href='#' ><i class='glyphicon glyphicon-file'></i><span>گزارش ها</span><i class='fa fa-angle-left pull-left'></i></a>";
                html += "<ul class='treeview-menu'>";
                foreach (var report in lst_reports)
                {
                    string active = "";
                    if (!string.IsNullOrEmpty(HttpContext.Current.Request["ReportID"]))
                        if (HttpContext.Current.Request["ReportID"] == report.ID.ToString())
                            active = "active";

                    html += "<li class='" + active + "'><a href='/Reports?ReportID=" + report.ID.ToString() + "&ReportTitle=" + report.Title + "'><i class='fa fa-circle-o'></i>" + report.Title + "</a></li>";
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