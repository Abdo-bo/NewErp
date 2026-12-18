using Almotkaml.HR.Domain.AccountingDomain;
using System;

namespace Almotkaml.HR.Domain.AccountigDomain.GovernmentBillDetailSalaryFactory
{
    public class GovernmentBillSalaryModifier
    {
        internal GovernmentBillSalaryModifier(GovernmentBillSalary governmentBillSalary)
        {
            GovernmentBillSalary = governmentBillSalary;
        }

        private GovernmentBillSalary GovernmentBillSalary { get; }

        public GovernmentBillSalaryModifier PaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == 0)
                throw new ArgumentOutOfRangeException(nameof(paymentMethod));

            GovernmentBillSalary.PaymentMethod = paymentMethod;

            if (paymentMethod == HR.PaymentMethod.Cash)
                GovernmentBillSalary.BondNumber = null;

            return this;
        }

        public GovernmentBillSalaryModifier BondNumber(long newBondNumber)
        {
            Check.MoreThanZero(newBondNumber, nameof(newBondNumber));
            GovernmentBillSalary.BondNumber = newBondNumber;

            return this;
        }
        public GovernmentBillSalaryModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            GovernmentBillSalary.Receiver = receiver;

            return this;
        }
        public GovernmentBillSalaryModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentBillSalary.Statement = statement;
            return this;
        }

        public GovernmentBillSalaryModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            GovernmentBillSalary.Date = date;
            return this;
        }
        /// <summary>
        /// تاريخ الصك
        /// </summary>
        /// <param name="date">تاريخ الصك</param>
        /// <returns></returns>
        public GovernmentBillSalaryModifier BondDate(DateTime? date)
        {
            if (date < DateTime.Now.AddYears(-30))
            {
                //GovernmentBillSalary.BondDate = null;
                return this;
            }

            GovernmentBillSalary.BondDate = date;
            return this;
        }
        public GovernmentBillSalaryModifier RecordNumber(int recordNumber)
        {
            Check.MoreThanZero(recordNumber, nameof(recordNumber));
            GovernmentBillSalary.RecordNumber = recordNumber;
            return this;
        }

        public GovernmentBillSalaryModifier Authorization(int? authorizationId)
        {
            if (authorizationId.GetValueOrDefault() <= 0)
            {
                GovernmentBillSalary.AuthorizationId = null;
                return this;
            }

            if (GovernmentBillSalary.AuthorizationId == authorizationId)
                return this;
            
            GovernmentBillSalary.AuthorizationId = authorizationId;
            return this;
        }


        public GovernmentBillSalaryModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (GovernmentBillSalary.CostCenterId == costCenterId)
                return this;

            GovernmentBillSalary.CostCenterId = costCenterId;
            return this;
        }

        public GovernmentBillSalaryModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            GovernmentBillSalary.CostCenterId = costCenter.CostCenterId;
            return this;
        }


        public GovernmentBillSalaryModifier CreditAccount(int accountId, decimal value, int fundBook, string _fundBookString,string _billNumberAsString)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            Check.MoreThanZero(value, nameof(value));
            Check.NotEmpty(_fundBookString, nameof(_fundBookString));
            //   GovernmentBillSalary.GovernmentBillDetails.Value = value;

            if (GovernmentBillSalary.CreditAccountId == accountId)
                return this;

            //GovernmentBillSalary.CreditAccount = null;
            GovernmentBillSalary.CreditAccountId = accountId;
            GovernmentBillSalary.FundBook = fundBook;
            GovernmentBillSalary.FundBookAsString = _fundBookString;
            GovernmentBillSalary.BillNumberAsString = _billNumberAsString;
            return this;
        }

        public GovernmentBillSalaryModifier CreditAccount(AccountingManual account, decimal value, int fundBook)
        {
            Check.NotNull(account, nameof(account));
            Check.MoreThanZero(value, nameof(value));
            GovernmentBillSalary.Value = value;

            if (account.AccountingManualId == GovernmentBillSalary.CreditAccountId)
                return this;

            //GovernmentBillSalary.CreditAccount = account;
            GovernmentBillSalary.CreditAccountId = account.AccountingManualId;
            GovernmentBillSalary.FundBook = fundBook;
            return this;
        }


        public GovernmentBillSalaryModifier ExtraDebtAccount(int? accountId, decimal? value)
        {
            if (accountId == null || value == null)
            {
                //GovernmentBillSalary.ExtraDebtAccount = null;
                GovernmentBillSalary.ExtraDebtAccountId = null;
                GovernmentBillSalary.ExtraValue = null;
                return this;
            }

            Check.MoreThanZero(accountId.Value, nameof(accountId));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBillSalary.ExtraValue = value;

            if (GovernmentBillSalary.ExtraDebtAccountId == accountId)
                return this;

//GovernmentBillSalary.ExtraDebtAccount = null;
            GovernmentBillSalary.ExtraDebtAccountId = accountId;
            return this;
        }

        public GovernmentBillSalaryModifier NoExtraDebtAccount()
        {
            GovernmentBillSalary.ExtraDebtAccountId = null;
            //GovernmentBillSalary.ExtraDebtAccount = null;
            GovernmentBillSalary.ExtraValue = null;
            return this;
        }

     
        public GovernmentBillSalaryModifier ExtraDebtAccount(AccountingManual account, decimal? value)
        {
            if (account == null || value == null)
            {
                //GovernmentBillSalary.ExtraDebtAccount = null;
                GovernmentBillSalary.ExtraDebtAccountId = null;
                GovernmentBillSalary.ExtraValue = null;
                return this;
            }

            Check.NotNull(account, nameof(account));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            //GovernmentBillSalary.ExtraDebtAccount = account;
            GovernmentBillSalary.ExtraDebtAccountId = account.AccountingManualId;
            GovernmentBillSalary.ExtraValue = value;
            return this;
        }
        /// <summary>
        /// add by ali alherbade
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        /// 
        public GovernmentBillSalaryModifier StampTaxAccount(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            // Check.MoreThanZero(settings.StampTaxAccount, nameof(settings.StampTax));

            GovernmentBillSalary.StampTaxAccountId = 0;//settings.StampTaxAccount;
            GovernmentBillSalary.StampTax = 0;// settings.Round(GovernmentBillSalary.Value, 1);
            return this;
        }

        public GovernmentBillSalaryModifier NoStampTaxAccount()
        {
            GovernmentBillSalary.StampTaxAccountId = null;
            //GovernmentBillSalary.StampTaxAccount = null;
            GovernmentBillSalary.StampTax = null;
            return this;
        }
        ///
        public GovernmentBillSalaryModifier DebtAccount(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (GovernmentBillSalary.DebtAccountId == accountId)
                return this;

            //GovernmentBillSalary.DebtAccount = null;
            GovernmentBillSalary.DebtAccountId = accountId;
            return this;
        }

        public GovernmentBillSalaryModifier DebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            //GovernmentBillSalary.DebtAccount = account;
            GovernmentBillSalary.DebtAccountId = account.AccountingManualId;
            return this;
        }


        public GovernmentBillSalary Confirm()
        {
            var predicate = (GovernmentBillSalary.PaymentMethod == HR.PaymentMethod.Bond
                     && GovernmentBillSalary.BondNumber == null)//تم تغير علامة == الي لا تساوي
                    || (GovernmentBillSalary.PaymentMethod == HR.PaymentMethod.Cash
                        && GovernmentBillSalary.BondNumber != null);// تم تغير لا تساوي الي تساوي

            if (predicate)
                throw new Exception("billBond should have a bondNumber , billCash shouldn't");

            return GovernmentBillSalary;
        }
    }
}