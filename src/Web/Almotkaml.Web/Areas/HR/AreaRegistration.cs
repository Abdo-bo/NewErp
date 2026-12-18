using System.Web.Mvc;

namespace Almotkaml.Web.Areas.HR
{
    public class HrAreaRegistration : AreaRegistration
    {
        public override string AreaName => "HR";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "HR_default",
                "HR/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new[] { "Almotkaml.HR.Mvc.Controllers" });
        }
    }
}
