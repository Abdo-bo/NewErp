using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Models
{
    public class BillReportModel : IValidatable
    {
        public IEnumerable<BillReportGridRow> BillReportGrid { get; set; } = new HashSet<BillReportGridRow>();
        public string DateTo { get; set; }
        public string DateFrom { get; set; }

        public void Validate(ModelState modelState)
        {
            if (DateFrom.ToDateTime() > DateTo.ToDateTime())
                modelState.AddError(m => this.DateTo, SharedMessages.InvalidDateRange);
        }
    }

    public class BillReportGridRow
    {
        public long BillId { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public IEnumerable<BillDetailGridRow> DetailGrid { get; set; } = new HashSet<BillDetailGridRow>();
    }

    public class BillDetailGridRow
    {
        public string AuthorizationNumber { get; set; }
        public string DocumentNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string Notes { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public string CostCenterName { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
    }
}
