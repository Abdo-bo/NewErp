using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public class CompanyInfoBusiness : Business, ICompanyInfoBusiness
    {
        internal CompanyInfoBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.CompanyInfo && permission;

        public CompanyInfoModel Get()
        {
            if (!HavePermission())
                return Null<CompanyInfoModel>(RequestState.NoPermission);

            var companyInfo = UnitOfWork.CompanyInfo.Load();

            if (companyInfo == null)
                throw new Exception("failed to load info !");

            return new CompanyInfoModel()
            {
                ShortName = companyInfo.ShortName,
                LongName = companyInfo.LongName,
                EnglishName = companyInfo.EnglishName,
                Email = companyInfo.Email,
                Address = companyInfo.Address,
                Mobile = companyInfo.Mobile,
                Phone = companyInfo.Phone,
                Website = companyInfo.Website,
                LogoPath = companyInfo.LogoPath,
                CanSubmit = ApplicationUser.Permissions.CompanyInfo_Update,
                DivisionInGovernment = companyInfo.DivisonInGovernment
            };
        }

        public bool Save(CompanyInfoModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CompanyInfo_Update))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var companyInfo = new CompanyInfo()
            {
                Email = model.Email,
                EnglishName = model.EnglishName,
                LongName = model.LongName,
                Mobile = model.Mobile,
                Address = model.Address,
                ShortName = model.ShortName,
                Website = model.Website,
                Phone = model.Phone,
                LogoPath = model.LogoPath,
                DivisonInGovernment = model.DivisionInGovernment
            };

            UnitOfWork.CompanyInfo.Save(companyInfo);

            UnitOfWork.Complete(n => n.CompanyInfo_Update);

            return SuccessEdit();
        }
    }
}