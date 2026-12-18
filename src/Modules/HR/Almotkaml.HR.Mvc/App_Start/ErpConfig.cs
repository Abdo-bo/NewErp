using Almotkaml.Erp;
using System;
using System.Configuration;

namespace Almotkaml.HR.Mvc
{
    public class ErpConfig
    {
        public AppConfig LoadConfig()
        {
            var config = new AppConfig()
            {
                //ConnectionString = ConfigurationManager.AppSettings["AccountingConnectionString"],
                //IsDemo = true,
                //RepositoryType = ErpRepository.GetType(ConfigurationManager.AppSettings["AccountingUnitOfWorkType"])


                  ConnectionString = ConfigurationManager.AppSettings["ConnectionString"],
                IsDemo = ConfigurationManager.AppSettings["Setting"] != "almo",
                RepositoryType = Type.GetType(ConfigurationManager.AppSettings["UnitOfWorkType"], true)
            };

            return config;
        }
    }
}