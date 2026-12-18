using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Almotkaml.HR.EntityCore.Repositories
{
 
     public class GovernmentBillDetailSalaryRepository : Repository<GovernmentBillDetailSalary>, IGovernmentBillDetailSalaryRepository
    {
        private HrDbContext Context { get; }
        internal GovernmentBillDetailSalaryRepository(HrDbContext context) : base(context)
        {
            Context = context;
        }
    }
}
