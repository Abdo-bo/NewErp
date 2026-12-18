using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Repository
{

    public interface IPromotionRepository : IRepository<Promotion>
    {
        IEnumerable<Promotion> GetPromotionByEmployeeId(int employeeid);
        bool CheckPromotionBy(int employeeId, DateTime date);
        IEnumerable<Promotion> GetEmployeePromotion();
    }
}
