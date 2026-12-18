using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillDetailFactory
{
    public class GovernmentBillDetailModifier
    {
        internal GovernmentBillDetailModifier(GovernmentBillDetail governmentBillDetail)
        {
            GovernmentBillDetail = governmentBillDetail;
        }

        private GovernmentBillDetail GovernmentBillDetail { get; }

        public GovernmentBillDetailModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentBillDetail.Statement = statement;
            return this;
        }

        public GovernmentBillDetailModifier Value(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            GovernmentBillDetail.Value = value;
            return this;
        }

   

        public GovernmentBillDetailModifier CreditAccount(int accountId, decimal value, int fundBook,string _fundBookString)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            Check.MoreThanZero(value, nameof(value));
            Check.NotEmpty(_fundBookString,nameof(_fundBookString));
            GovernmentBillDetail.Value = value;
            return this;
        }

        public GovernmentBillDetailModifier CreditAccount(AccountingManual account, decimal value, int fundBook)
        {
            Check.NotNull(account, nameof(account));
            Check.MoreThanZero(value, nameof(value));
            GovernmentBillDetail.Value = value;
            return this;
        }


        public GovernmentBillDetailModifier ExtraDebtAccount(int? accountId, decimal? value)
        {
            if (accountId == null || value == null)
            {
                GovernmentBillDetail.ExtraDebtAccount = null;
                GovernmentBillDetail.ExtraDebtAccountId = null;
                return this;
            }

            Check.MoreThanZero(accountId.Value, nameof(accountId));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");


            if (GovernmentBillDetail.ExtraDebtAccountId == accountId)
                return this;

            GovernmentBillDetail.ExtraDebtAccount = null;
            GovernmentBillDetail.ExtraDebtAccountId = accountId;
            return this;
        }

        public GovernmentBillDetailModifier NoExtraDebtAccount()
        {
            GovernmentBillDetail.ExtraDebtAccountId = null;
            GovernmentBillDetail.ExtraDebtAccount = null;
            return this;
        }

        public GovernmentBillDetailModifier ExtraDebtAccount(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.TaxAccount, nameof(settings.TaxAccount));

            GovernmentBillDetail.ExtraDebtAccountId = settings.TaxAccount;
            return this;
        }

        public GovernmentBillDetailModifier ExtraDebtAccount(AccountingManual account, decimal? value)
        {
            if (account == null || value == null)
            {
                GovernmentBillDetail.ExtraDebtAccount = null;
                GovernmentBillDetail.ExtraDebtAccountId = null;
                return this;
            }

            Check.NotNull(account, nameof(account));

            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot ve zero");

            GovernmentBillDetail.ExtraDebtAccount = account;
            GovernmentBillDetail.ExtraDebtAccountId = account.AccountingManualId;
            return this;
        }
        /// <summary>
        /// add by ali alherbade
        /// </summary>
        /// <param name="settings"></param>
        /// <returns></returns>
        /// 
        public GovernmentBillDetailModifier StampTaxAccount(ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));
            Check.MoreThanZero(settings.StampTaxAccount, nameof(settings.StampTax));

           
            return this;
        }

      
        public GovernmentBillDetailModifier DebtAccount(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (GovernmentBillDetail.DebtAccountId == accountId)
                return this;

            GovernmentBillDetail.DebtAccount = null;
            GovernmentBillDetail.DebtAccountId = accountId;
            return this;
        }

        public GovernmentBillDetailModifier DebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentBillDetail.DebtAccount = account;
            GovernmentBillDetail.DebtAccountId = account.AccountingManualId;
            return this;
        }

        public GovernmentBillDetail Confirm() => GovernmentBillDetail;
       
    }
}