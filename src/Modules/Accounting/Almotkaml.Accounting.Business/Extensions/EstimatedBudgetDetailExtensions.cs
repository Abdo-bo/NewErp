using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using System.Collections.Generic;
using System.Linq;
using EstimatedBudgetDetail = Almotkaml.Accounting.Domain.EstimatedBudgetDetail;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class EstimatedBudgetDetailExtensions
    {
        public static IList<EstimatedBudgetDetailGridRow> ToDetailGrid(this IEnumerable<EstimatedBudgetDetail> estimatedBudgetDetails, IUnitOfWork unitOfWork, bool calculate, bool singleAnalyticalLevel)
        {
            if (calculate)
            {
                return estimatedBudgetDetails.Select(d => new EstimatedBudgetDetailGridRow()
            {
                EstimatedBudgetDetailId = d.EstimatedBudgetDetailId,
                Field1 = d.Rule1 ? Calculate(d.Field1, d.CostCenterId1, unitOfWork, singleAnalyticalLevel) : d.Field1,
                Field2 = d.Rule2 ? Calculate(d.Field2, d.CostCenterId2, unitOfWork, singleAnalyticalLevel) : d.Field2,
                Field3 = d.Rule3 ? Calculate(d.Field3, d.CostCenterId3, unitOfWork, singleAnalyticalLevel) : d.Field3,
                Field4 = d.Rule4 ? Calculate(d.Field4, d.CostCenterId4, unitOfWork, singleAnalyticalLevel) : d.Field4,
                Field5 = d.Rule5 ? Calculate(d.Field5, d.CostCenterId5, unitOfWork, singleAnalyticalLevel) : d.Field5,
                Field6 = d.Rule6 ? Calculate(d.Field6, d.CostCenterId6, unitOfWork, singleAnalyticalLevel) : d.Field6,
                Field7 = d.Rule7 ? Calculate(d.Field7, d.CostCenterId7, unitOfWork, singleAnalyticalLevel) : d.Field7,
                Field8 = d.Rule8 ? Calculate(d.Field8, d.CostCenterId8, unitOfWork, singleAnalyticalLevel) : d.Field8,
                Field9 = d.Rule9 ? Calculate(d.Field9, d.CostCenterId9, unitOfWork, singleAnalyticalLevel) : d.Field9,
                Field10 = d.Rule10 ? Calculate(d.Field10, d.CostCenterId10, unitOfWork, singleAnalyticalLevel) : d.Field10,
                Rule1 = d.Rule1 ? d.Field1 : string.Empty,
                Rule2 = d.Rule2 ? d.Field2 : string.Empty,
                Rule3 = d.Rule3 ? d.Field3 : string.Empty,
                Rule4 = d.Rule4 ? d.Field4 : string.Empty,
                Rule5 = d.Rule5 ? d.Field5 : string.Empty,
                Rule6 = d.Rule6 ? d.Field6 : string.Empty,
                Rule7 = d.Rule7 ? d.Field7 : string.Empty,
                Rule8 = d.Rule8 ? d.Field8 : string.Empty,
                Rule9 = d.Rule9 ? d.Field9 : string.Empty,
                Rule10 = d.Rule10 ? d.Field10 : string.Empty,
                CostCenterId1 = d.CostCenterId1,
                CostCenterId2 = d.CostCenterId2,
                CostCenterId3 = d.CostCenterId3,
                CostCenterId4 = d.CostCenterId4,
                CostCenterId5 = d.CostCenterId5,
                CostCenterId6 = d.CostCenterId6,
                CostCenterId7 = d.CostCenterId7,
                CostCenterId8 = d.CostCenterId8,
                CostCenterId9 = d.CostCenterId9,
                CostCenterId10 = d.CostCenterId10,
            }).ToList();
        
        }


            return estimatedBudgetDetails.Select(d => new EstimatedBudgetDetailGridRow()
        {
            EstimatedBudgetDetailId = d.EstimatedBudgetDetailId,
                Field1 = d.Rule1 ? string.Empty : d.Field1,
                Field2 = d.Rule2 ? string.Empty : d.Field2,
                Field3 = d.Rule3 ? string.Empty : d.Field3,
                Field4 = d.Rule4 ? string.Empty : d.Field4,
                Field5 = d.Rule5 ? string.Empty : d.Field5,
                Field6 = d.Rule6 ? string.Empty : d.Field6,
                Field7 = d.Rule7 ? string.Empty : d.Field7,
                Field8 = d.Rule8 ? string.Empty : d.Field8,
                Field9 = d.Rule9 ? string.Empty : d.Field9,
                Field10 = d.Rule10 ? string.Empty : d.Field10,
                Rule1 = d.Rule1 ? d.Field1 : string.Empty,
                Rule2 = d.Rule2 ? d.Field2 : string.Empty,
                Rule3 = d.Rule3 ? d.Field3 : string.Empty,
                Rule4 = d.Rule4 ? d.Field4 : string.Empty,
                Rule5 = d.Rule5 ? d.Field5 : string.Empty,
                Rule6 = d.Rule6 ? d.Field6 : string.Empty,
                Rule7 = d.Rule7 ? d.Field7 : string.Empty,
                Rule8 = d.Rule8 ? d.Field8 : string.Empty,
                Rule9 = d.Rule9 ? d.Field9 : string.Empty,
                Rule10 = d.Rule10 ? d.Field10 : string.Empty,
                CostCenterId1 = d.CostCenterId1,
                CostCenterId2 = d.CostCenterId2,
                CostCenterId3 = d.CostCenterId3,
                CostCenterId4 = d.CostCenterId4,
                CostCenterId5 = d.CostCenterId5,
                CostCenterId6 = d.CostCenterId6,
                CostCenterId7 = d.CostCenterId7,
                CostCenterId8 = d.CostCenterId8,
                CostCenterId9 = d.CostCenterId9,
                CostCenterId10 = d.CostCenterId10,
            }).ToList();
    }

    public static string Calculate(string value, int? costCenterId, IUnitOfWork unitOfWork, bool singleAnalyticalLevel)
            =>
                string.IsNullOrWhiteSpace(value)
                    ? string.Empty
                    : unitOfWork.AccountingManuals.Calculate(value, costCenterId, singleAnalyticalLevel).ToString("##,##0.000");
    }
}