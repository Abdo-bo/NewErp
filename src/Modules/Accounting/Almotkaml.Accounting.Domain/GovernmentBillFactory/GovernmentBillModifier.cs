using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillFactory
{
    public class GovernmentBillModifier
    {
        internal GovernmentBillModifier(GovernmentBill governmentBill)
        {
            GovernmentBill = governmentBill;
        }

        private GovernmentBill GovernmentBill { get; }

        public GovernmentBillModifier PaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == 0)
                throw new ArgumentOutOfRangeException(nameof(paymentMethod));

            GovernmentBill.PaymentMethod = paymentMethod;

            if (paymentMethod == Accounting.PaymentMethod.Cash)
                GovernmentBill.BondNumber = null;

            return this;
        }

        public GovernmentBillModifier BondNumber(long newBondNumber)
        {
            Check.MoreThanZero(newBondNumber, nameof(newBondNumber));
            GovernmentBill.BondNumber = newBondNumber;

            return this;
        }
        public GovernmentBillModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            GovernmentBill.Receiver = receiver;

            return this;
        }
        public GovernmentBillModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentBill.Statement = statement;
            return this;
        }

        public GovernmentBillModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            GovernmentBill.Date = date;
            return this;
        }
        /// <summary>
        /// تاريخ الصك
        /// </summary>
        /// <param name="date">تاريخ الصك</param>
        /// <returns></returns>
        public GovernmentBillModifier BondDate(DateTime? date)
        {
            if (date < DateTime.Now.AddYears(-30))
            {
                //GovernmentBill.BondDate = null;
                return this;
            }

            GovernmentBill.BondDate = date;
            return this;
        }
        public GovernmentBillModifier RecordNumber(int recordNumber)
        {
            Check.MoreThanZero(recordNumber, nameof(recordNumber));
            GovernmentBill.RecordNumber = recordNumber;
            return this;
        }

        public GovernmentBillModifier Authorization(int? authorizationId)
        {
            if (authorizationId.GetValueOrDefault() <= 0)
            {
                GovernmentBill.Authorization = null;
                GovernmentBill.AuthorizationId = null;
                return this;
            }

            if (GovernmentBill.AuthorizationId == authorizationId)
                return this;

            GovernmentBill.Authorization = null;
            GovernmentBill.AuthorizationId = authorizationId;
            return this;
        }

        public GovernmentBillModifier Authorization(Authorization authorization)
        {
            GovernmentBill.Authorization = authorization;
            GovernmentBill.AuthorizationId = authorization?.AuthorizationId;
            return this;
        }

        public GovernmentBillModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (GovernmentBill.CostCenterId == costCenterId)
                return this;

            GovernmentBill.CostCenter = null;
            GovernmentBill.CostCenterId = costCenterId;
            return this;
        }

        public GovernmentBillModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            GovernmentBill.CostCenter = costCenter;
            GovernmentBill.CostCenterId = costCenter.CostCenterId;
            return this;
        }


        public GovernmentBillModifier CreditAccount(int accountId, decimal value, int fundBook, string _fundBookString)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            Check.MoreThanZero(value, nameof(value));
            Check.NotEmpty(_fundBookString, nameof(_fundBookString));
            //   GovernmentBill.GovernmentBillDetails.Value = value;

            if (GovernmentBill.CreditAccountId == accountId)
                return this;

            GovernmentBill.CreditAccount = null;
            GovernmentBill.CreditAccountId = accountId;
            GovernmentBill.FundBook = fundBook;
            GovernmentBill.FundBookAsString = _fundBookString;
            return this;
        }

        public GovernmentBillModifier CreditAccount(AccountingManual account, decimal value, int fundBook)
        {
            Check.NotNull(account, nameof(account));
            Check.MoreThanZero(value, nameof(value));
            GovernmentBill.Value = value;

            if (account.AccountingManualId == GovernmentBill.CreditAccountId)
                return this;

            GovernmentBill.CreditAccount = account;
            GovernmentBill.CreditAccountId = account.AccountingManualId;
            GovernmentBill.FundBook = fundBook;
            return this;
        }


        public GovernmentBillModifier ExtraDebtAccount(int? accountId, decimal? value)
        {
            if (accountId == null || value == null)
            {
                GovernmentBill.ExtraDebtAccount = null;
                GovernmentBill.ExtraDebtAccountId = null;
                GovernmentBill.ExtraValue = null;
                return this;
            }

            Check.MoreThanZero(accountId.Value, nameof(accountId));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBill.ExtraValue = value;

            if (GovernmentBill.ExtraDebtAccountId == accountId)
                return this;

            GovernmentBill.ExtraDebtAccount = null;
            GovernmentBill.ExtraDebtAccountId = accountId;
            return this;
        }

        public GovernmentBillModifier NoExtraDebtAccount()
        {
            GovernmentBill.ExtraDebtAccountId = null;
            GovernmentBill.ExtraDebtAccount = null;
            GovernmentBill.ExtraValue = null;
            return this;
        }

        public GovernmentBillModifier ExtraDebtAccount(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.TaxAccount, nameof(settings.TaxAccount));

            GovernmentBill.ExtraDebtAccountId = settings.TaxAccount;
            GovernmentBill.ExtraValue = settings.Round(GovernmentBill.Value, 0);
            return this;
        }

        public GovernmentBillModifier ExtraDebtAccount(AccountingManual account, decimal? value)
        {
            if (account == null || value == null)
            {
                GovernmentBill.ExtraDebtAccount = null;
                GovernmentBill.ExtraDebtAccountId = null;
                GovernmentBill.ExtraValue = null;
                return this;
            }

            Check.NotNull(account, nameof(account));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBill.ExtraDebtAccount = account;
            GovernmentBill.ExtraDebtAccountId = account.AccountingManualId;
            GovernmentBill.ExtraValue = value;
            return this;
        }
        /// <summary>
        /// add by ali alherbade
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        /// 
        public GovernmentBillModifier StampTaxAccount(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.StampTaxAccount, nameof(settings.StampTax));

            GovernmentBill.StampTaxAccountId = settings.StampTaxAccount;
            GovernmentBill.StampTax = settings.Round(GovernmentBill.Value, 1);
            return this;
        }

        public GovernmentBillModifier NoStampTaxAccount()
        {
            GovernmentBill.StampTaxAccountId = null;
            GovernmentBill.StampTaxAccount = null;
            GovernmentBill.StampTax = null;
            return this;
        }
        ///
        public GovernmentBillModifier DebtAccount(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (GovernmentBill.DebtAccountId == accountId)
                return this;

            GovernmentBill.DebtAccount = null;
            GovernmentBill.DebtAccountId = accountId;
            return this;
        }

        public GovernmentBillModifier DebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentBill.DebtAccount = account;
            GovernmentBill.DebtAccountId = account.AccountingManualId;
            return this;
        }


        public GovernmentBill Confirm()
        {
            var predicate = (GovernmentBill.PaymentMethod == Accounting.PaymentMethod.Bond
                     && GovernmentBill.BondNumber == null)//تم تغير علامة == الي لا تساوي
                    || (GovernmentBill.PaymentMethod == Accounting.PaymentMethod.Cash
                        && GovernmentBill.BondNumber != null);// تم تغير لا تساوي الي تساوي

            if (predicate)
                throw new Exception("billBond should have a bondNumber , billCash shouldn't");

            return GovernmentBill;
        }
    }
}