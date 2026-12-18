using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class SalaryImprovementRepository : Repository<SalaryImprovement>, ISalaryImprovementRepository
    {
        private HrDbContext Context { get; }

        internal SalaryImprovementRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }
       
     
    }


}