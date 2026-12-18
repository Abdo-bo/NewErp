 
using Almotkaml;
using Almotkaml.HR.Business;
using Almotkaml.HR.Models;
using Almotkaml.HR.Mvc.Controllers;
using Almotkaml.HR.Mvc.Library;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;


namespace AlmotkamlArchive
{
    public class AjaxController : BaseController
    {

        private string Prefix { get; set; }
        //private string ControllerName { get; set; }
        private bool Skip { get; set; }

        public AjaxController()
        {
            Skip = false;

            if (Authentication.IsLoggedIn)
            {
                Authentication.ToLogin = true;
            }
        }

        private void Check(string controller)
        {
            switch (controller)
            {
                case "Country":
                    Prefix = "Cou";
                    //ControllerName = "Country";
                 
                    break;

                //case "InternalExport":
                //    Prefix = "Int";
                //    ControllerName = "InternalExport";
                //    break;

                //case "Import":
                //    Prefix = "Imp";
                //    ControllerName = "Import";
                //    break;

                //case "RedirectionExternalExport":
                //    Prefix = "Ext";
                //    ControllerName = "RedirectionExternalExport";
                //    break;

                //case "RedirectionInternalExport":
                //    Prefix = "Int";
                //    ControllerName = "RedirectionInternalExport";
                //    break;

                //case "RedirectionImport":
                //    Prefix = "Imp";
                //    ControllerName = "RedirectionImport";
                //    break;

                default:
                    Skip = true;
                    break;
            }
        }

        public ActionResult CountryDropDownList(object selectedinstitutiont = null, string con = null)
        {

            var CountList = HumanResource.Ajax.Create();

          //ViewData[ControllerName + ".CountryId_List"] = new SelectList(CountList.CountryList, "CountryId", "Name", selectedinstitutiont);
            if (Request.IsAjaxRequest())
            {

                return Json(CountList, JsonRequestBehavior.AllowGet);
            }
            return Json(CountList, JsonRequestBehavior.AllowGet);
        }


    }
}