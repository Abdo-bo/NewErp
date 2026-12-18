using Almotkaml.Accounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ICanceledBondTempBusiness
    {
    //code haithem 29-9-2019
        CanceledBondsTempModel Index(int bankAccountId);
        CanceledBondsTempModel Index();
        CanceledBondsTempModel Prepare();
        CanceledBondsTempModel Report();
        bool Find(CanceledBondsTempModel model, int id);
        CanceledBondsTempModel Find(int id);
        bool Close(int id);
        bool Create(CanceledBondsTempModel model);
        bool Edit(CanceledBondsTempModel model);
        bool Delete(CanceledBondsTempModel model);
        void Refresh(CanceledBondsTempModel model);
        bool Select(CanceledBondsTempModel model);
        bool Save(CanceledBondsTempModel model);
        bool Approval(CanceledBondsTempModel model, int id);
    }
}
