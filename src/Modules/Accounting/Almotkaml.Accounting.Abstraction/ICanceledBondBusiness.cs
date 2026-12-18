using Almotkaml.Accounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ICanceledBondBusiness
    {
        CanceledBondsModel Index();
        //CanceledBondsModel Prepare();
        bool Search(CanceledBondsModel model);
        CanceledBondsModel Find(long id);
    }
}
