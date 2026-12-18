using Almotkaml.Accounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IBondBusiness
    {
        BondModel Index(long? bondNumber, int? bankAccountId);
       // BondModel Index();
        BondModel Prepare();
        bool Search(BondModel model);
        //BondModel Report();
        //bool Find(BondModel model, int id);
        //BondModel Find(int id);
        ////  bool Close(CanceledBondsTempModel model);
        //void Refresh(BondModel model);
        //bool Select(BondModel model);
    }
}
