using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IAdvancePaymentDetailsRepository : IRepository<AdvancePaymentDetails>
    {
        IEnumerable<AdvancePaymentDetails> GetAllByDate(DateTime dateFrom, DateTime dateTo);
        AdvancePaymentDetails GetAdvancePaymentDetailsById(int Id);
        IEnumerable<AdvancePaymentDetails> GetAdvancePaymentDetailsByRepayment(int Id);
        IEnumerable<AdvancePaymentDetails> GetAllByMonthDate(int year, int month);
    }
}