using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Entities;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CompanyInfoRepository : ICompanyInfoRepository
    {
        internal CompanyInfoRepository(AccountingDbContext context, UnitOfWork unitOfWork)
        {
            Context = context;
        }
        private AccountingDbContext Context { get; }

        public CompanyInfo Load()
        {
            var domainCompanyInfo = new CompanyInfo();

            foreach (var dbCompanyInfo in Context.Info.ToList())
            {
                var type = domainCompanyInfo.GetType().GetProperty(dbCompanyInfo.Name).PropertyType;

                var value = Convert.ChangeType(dbCompanyInfo.Value, type);

                domainCompanyInfo.SetValue(dbCompanyInfo.Name, value);
            }
            return domainCompanyInfo;
        }

        public void Save(CompanyInfo companyInfo)
        {
            var dbCompanyInfos = Context.Info.ToList();

            foreach (var domainCompanyInfoProperty in companyInfo.GetType().GetProperties())
            {
                var dbCompanyInfo = dbCompanyInfos.FirstOrDefault(s => s.Name == domainCompanyInfoProperty.Name);

                var domainValue = domainCompanyInfoProperty.GetValue(companyInfo)?.ToString();

                if (dbCompanyInfo != null)
                    dbCompanyInfo.Value = domainValue;
                else
                    Context.Info.Add(new Info()
                    {
                        Name = domainCompanyInfoProperty.Name,
                        Value = domainValue
                    });
            }
        }

    }
}