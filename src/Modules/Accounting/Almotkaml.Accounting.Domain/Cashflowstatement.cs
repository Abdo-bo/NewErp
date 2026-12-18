using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class Cashflowstatement
    {
        private Cashflowstatement()
        {

        }
        public Cashflowstatement(string title, string dateto, string dateFrom, decimal costCenterId)
        {
            Title = title;
            DateTo = dateto;
            DateFrom = dateFrom;
            CostCenterId = costCenterId;

        }
        public int Cashflowstatementid { get; private set; }
        public string Title { get; private set; }
        public decimal CostCenterId { get; private set; }
        public string DateFrom { get; private set; }
        public string DateTo { get; private set; }

        public ICollection<CashflowstatementDetail> CashflowstatementDetails { get; } = new HashSet<CashflowstatementDetail>();

        public void Modify(string title, string dateto, string dateFrom)
        {
            Title = title;
            DateTo = dateto;
            DateFrom = dateFrom;
        }
    }
}