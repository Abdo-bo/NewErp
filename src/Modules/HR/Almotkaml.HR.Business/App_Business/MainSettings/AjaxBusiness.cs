using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Linq;
using Almotkaml.HR.Abstraction;
using System.Collections.Generic;
using Almotkaml.HR.Business.Extensions;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AjaxBusiness : Business, IAjaxBusiness
    {
        public AjaxBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        //private bool HavePermission(bool permission = true)
        //    => ApplicationUser.Permissions.a && permission;



        public AjaxModel Create()
        {
         
            return new AjaxModel
            {

                CountryGrid = UnitOfWork.Countries.GetAll().ToGrid(),
           
             CountryModel =
                {
                   CountryList =   UnitOfWork.Countries.GetAll().ToList ()    ,
               }

            };

        }
    }
}