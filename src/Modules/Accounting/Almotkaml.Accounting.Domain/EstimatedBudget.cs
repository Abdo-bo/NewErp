using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class EstimatedBudget
    {
        private EstimatedBudget()
        {
            
        }
        public EstimatedBudget(string title,DateTime date)
        {
            Title = title;
            Date = date;
        }
        public int EstimatedBudgetId { get; private set; }
        public string Title { get; private set; }
        public DateTime Date { get; private set; }
        public ICollection<EstimatedBudgetDetail> EstimatedBudgetDetails { get; } = new HashSet<EstimatedBudgetDetail>();

        public void Modify(string title, DateTime date)
        {
            Title = title;
            Date = date;
        }
    }
}