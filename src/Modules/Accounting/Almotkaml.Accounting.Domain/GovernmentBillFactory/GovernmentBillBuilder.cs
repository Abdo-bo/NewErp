using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillFactory
{
    public class GovernmentBillBuilder : IPaymentTypeHolder, IStatementHolder, IExtraDebtAccountHolder,
        IBondNumberHolder, IReceiverHolder, INumberHolder, IDateHolder, IBondDateHolder, IRecordNumberHolder,
       IFundBookHolder, ICostCenterHolder, ICreditAccountHolder, IDebtAccountHolder, IBuild
    {
        internal GovernmentBillBuilder() { }

        private GovernmentBill GovernmentBill { get; } = new GovernmentBill();

        public IBondNumberHolder BillBond()
        {
            GovernmentBill.PaymentMethod = PaymentMethod.Bond;
            return this;
        }

        public IReceiverHolder BillCash()
        {
            GovernmentBill.PaymentMethod = PaymentMethod.Cash;
            return this;
        }

        public IReceiverHolder WithBondNumber(long bondNumber)
        {
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            GovernmentBill.BondNumber = bondNumber;

            return this;
        }
        public IReceiverHolder WithStatement(string statement)
        {
            GovernmentBill.Statement = statement;
            return this;
        }
        //public IStatementHolder WithReceiver(string receiver)
        //{
        //    Check.NotEmpty(receiver, nameof(receiver));
        //    GovernmentBill.Receiver = receiver;

        //    return this;
        //}


        public IDateHolder WithNumber(long number, string billNumberAsString)
        {
            Check.MoreThanZero(number, nameof(number));
            Check.NotNull(billNumberAsString, nameof(billNumberAsString));
            GovernmentBill.Number = number;
            GovernmentBill.BillNumberAsString = billNumberAsString;
            return this;
        }



        public IBondDateHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            GovernmentBill.Date = date;

            return this;
        }

        // add by ali alherbade 8-5-2019
        public IRecordNumberHolder WithBondDate(DateTime? date)
        {
            if (date < DateTime.Now.AddYears(-30))
            {
                GovernmentBill.BondDate = DateTime.Now;
                return this;
            }
            //throw new ArgumentOutOfRangeException(nameof(date));

            GovernmentBill.BondDate = date;

            return this;
        }
        public IFundBookHolder WithRecordNumber(int recordNumber)
        {
            Check.MoreThanZero(recordNumber, nameof(recordNumber));
            GovernmentBill.RecordNumber = recordNumber;
            return this;
        }

        //public IAuthorizationHolder InFundBook(int fundBook,string fundBookString)
        //{
        //    Check.MoreThanZero(fundBook, nameof(fundBook));
        //    Check.NotNull(fundBookString,nameof(fundBookString));
        //    GovernmentBill.FundBook = fundBook;
        //    GovernmentBill.FundBookAsString = fundBookString;
        //    return this;
        //}



        public ICreditAccountHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));
            GovernmentBill.CostCenterId = costCenterId;
            return this;
        }

        public ICreditAccountHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            GovernmentBill.CostCenter = costCenter;
            GovernmentBill.CostCenterId = costCenter.CostCenterId;
            return this;
        }
        public IExtraDebtAccountHolder WithCreditAccountId(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            GovernmentBill.CreditAccountId = accountId;
            return this;
        }

        public IExtraDebtAccountHolder WithCreditAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentBill.CreditAccount = account;
            GovernmentBill.CreditAccountId = account.AccountingManualId;
            return this;
        }

        public IDebtAccountHolder WithTaxAccoun(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.TaxAccount, nameof(settings.TaxAccount));
            GovernmentBill.ExtraDebtAccountId = settings.TaxAccount;
            GovernmentBill.ExtraValue = settings.Round(GovernmentBill.Value, 0);
            return this;
        }

        public IDebtAccountHolder WithStampTaxAccoun(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.StampTaxAccount, nameof(settings.StampTaxAccount));
            //GovernmentBill.
            GovernmentBill.StampTaxAccountId = settings.StampTaxAccount;
            GovernmentBill.StampTax = settings.Round(GovernmentBill.Value, 1);
            return this;
        }

        public IDebtAccountHolder WithExtraDebtAccountId(int accountId, decimal value)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBill.ExtraDebtAccountId = accountId;
            GovernmentBill.ExtraValue = value;
            return this;
        }

        public IDebtAccountHolder WithExtraDebtAccount(AccountingManual account, decimal value)
        {
            Check.NotNull(account, nameof(account));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBill.ExtraDebtAccount = account;
            GovernmentBill.ExtraDebtAccountId = account.AccountingManualId;
            GovernmentBill.ExtraValue = value;
            return this;
        }

        public IBuild WithDebtAccountId(int accountId)
        {

            Check.MoreThanZero(accountId, nameof(accountId));
            GovernmentBill.DebtAccountId = accountId;
            return this;
        }

        public IBuild WithDebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentBill.DebtAccount = account;
            GovernmentBill.DebtAccountId = account.AccountingManualId;
            return this;
        }


        public GovernmentBill Biuld() => GovernmentBill;

        public INumberHolder WithReceiver(string receiver)

        {
            Check.NotEmpty(receiver, nameof(receiver));

            GovernmentBill.Receiver = receiver;
            return this;
        }


        public ICostCenterHolder InFundBook(int fundBook, string fundBookString)
        {
            Check.MoreThanZero(fundBook, nameof(fundBook));
            Check.NotNull(fundBookString, nameof(fundBookString));
            GovernmentBill.FundBook = fundBook;
            GovernmentBill.FundBookAsString = fundBookString;
            return this;
        }
        public ICostCenterHolder WithAuthorizationId(int? authorizationId)
        {
            GovernmentBill.Authorization = null;
            GovernmentBill.AuthorizationId = null;
            return this;
        }

        public ICostCenterHolder WithAuthorization(Authorization authorization)
        {
            GovernmentBill.Authorization = authorization;
            GovernmentBill.AuthorizationId = authorization?.AuthorizationId;
            return this;
        }

        INumberHolder IStatementHolder.WithStatement(string statement)
        {
            GovernmentBill.Statement = statement;
            return this;
        }

        IStatementHolder IReceiverHolder.WithReceiver(string receiver)
        {
            GovernmentBill.Receiver = receiver;
            return this;
        }

    }
}