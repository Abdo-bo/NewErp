using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IEstimatedBudgetBusiness
    {
        EstimatedBudgetIndexModel Index();
        EstimatedBudgetFormModel Prepare();
        EstimatedBudgetFormModel Find(long id);
        void Refresh(EstimatedBudgetFormModel model);
        bool Save(EstimatedBudgetFormModel model);
        bool AddRow(EstimatedBudgetFormModel model);
        bool RemoveRow(EstimatedBudgetFormModel model);
        bool Delete(EstimatedBudgetFormModel model);
        bool View(EstimatedBudgetReportModel model);
    }
}