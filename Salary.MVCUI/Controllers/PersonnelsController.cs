using Base.ServiceLayer;
using Base.ServiceLayer.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Salary.MVCUI.Controllers
{
    public class PersonnelsController : Controller
    {
        // GET: Personnels
        public ActionResult Index()
        {

            CompanyWebAPIHelper Companyhelper = new CompanyWebAPIHelper();
            ViewData["Company"] = Companyhelper.Select();

            OrganizationChartWebAPIHelper Organizationhelper = new OrganizationChartWebAPIHelper();
            ViewData["Organization"] = Organizationhelper.Select();

            OrganizationRoleWebAPIHelper OrganizationRolehelper = new OrganizationRoleWebAPIHelper();
            ViewData["OrganizationRole"] = OrganizationRolehelper.Select();

            return View();

        }
        public ActionResult GetList([DataSourceRequest] DataSourceRequest dsRequest)
        {
            List<NaturalPersonViewModel> lst = new List<NaturalPersonViewModel>();
            NaturalPersonWebAPIHelper helper = new NaturalPersonWebAPIHelper();
            lst = helper.SelectPersonnel().ToList();
            if (lst != null)
                return Json(lst.ToDataSourceResult(dsRequest), JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetList2()
        {
            List<Model.TypeManagement> lst = new List<Model.TypeManagement>();
            NaturalPersonWebAPIHelper helper = new NaturalPersonWebAPIHelper();
            lst = helper.SelectPersonnel().Select(q => new Model.TypeManagement() { ID = q.ID, RelatedTable = "", Title = q.Name + " " + q.Family, Value = q.ID }).ToList();
            if (lst != null)
                return Json(lst, JsonRequestBehavior.AllowGet);
            else
                return null;
        }

        public ActionResult GetPersonnelRoles(int PersonnelID)
        {
            NaturalPersonViewModel person = new NaturalPersonViewModel();
            NaturalPersonWebAPIHelper helper = new NaturalPersonWebAPIHelper();
            person = helper.SelectByID(PersonnelID.ToString());

            List<OrganizationPositionViewModel> lst = new List<OrganizationPositionViewModel>();
            OrganizationPositionWebAPIHelper helper2 = new OrganizationPositionWebAPIHelper();

            OrganizationRoleWebAPIHelper helper3 = new OrganizationRoleWebAPIHelper();
            OrganizationChartWebAPIHelper helper4 = new OrganizationChartWebAPIHelper();
            CompanyWebAPIHelper helper5 = new CompanyWebAPIHelper();

            lst = helper2.Select(PersonnelID);

            string html = "";

            foreach (var item in lst)
            {
                OrganizationRoleViewModel2 role = helper3.SelectByID(item.OrganizationRoleID);
                OrganizationChartViewModel chart = helper4.SelectByID(role.OrganizationChartID);
                CompanyViewModel company = helper5.Select(chart.CompanyID);
                html += company.CompanyName + " | " + chart.Title + " | " + role.RoleTitle + "<br>";
            }
            return Content(html);
        }

        public ActionResult IsUser(int PersonnelID)
        {
            List<UserViewModel> lst = new List<UserViewModel>();
            UserWebAPIHelper helper = new UserWebAPIHelper();
            lst = helper.Select2();
            string html = "0";
            if (lst.Any(q => q.NaturalPersonID == PersonnelID))
            {
                html = "1";
            }
            return Content(html);
        }

    }
}