using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class AssetGroup
    {
        public static AssetGroup New(string name, int depreciationRate, int debtAccountId, int creditAccountId, string title)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotEmpty(title, nameof(title));
            Check.ZeroOrMore(depreciationRate, nameof(depreciationRate));

            if (depreciationRate > 100)
                throw new ArgumentOutOfRangeException(nameof(depreciationRate));

            Check.MoreThanZero(debtAccountId, nameof(debtAccountId));
            Check.MoreThanZero(creditAccountId, nameof(creditAccountId));

            return new AssetGroup()
            {
                Name = name,
                DepreciationRate = depreciationRate,
                CreditAccountId = creditAccountId,
                DebtAccountId = debtAccountId,
                AssetsTitle = title
            };
        }
        public static AssetGroup New(string name, int depreciationRate, AccountingManual debtAccount, AccountingManual creditAccount, string title)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotEmpty(title, nameof(title));
            Check.ZeroOrMore(depreciationRate, nameof(depreciationRate));

            if (depreciationRate > 100)
                throw new ArgumentOutOfRangeException(nameof(depreciationRate));

            Check.NotNull(debtAccount, nameof(debtAccount));
            Check.NotNull(creditAccount, nameof(creditAccount));

            return new AssetGroup()
            {
                Name = name,
                DepreciationRate = depreciationRate,
                CreditAccountId = creditAccount.AccountingManualId,
                DebtAccountId = debtAccount.AccountingManualId,
                CreditAccount = creditAccount,
                DebtAccount = debtAccount,
                AssetsTitle = title
            };
        }

        private AssetGroup()
        {

        }

        public int AssetGroupId { get; private set; }
        public string Name { get; private set; }
        public int DepreciationRate { get; private set; }
        public int DebtAccountId { get; private set; }
        public AccountingManual DebtAccount { get; private set; }
        public int CreditAccountId { get; private set; }
        public AccountingManual CreditAccount { get; private set; }
        public string AssetsTitle { get; set; }
        public ICollection<Asset> Assets { get; } = new HashSet<Asset>();
        public ICollection<AssetGroupField> AssetGroupFields { get; } = new HashSet<AssetGroupField>();

        public void Modify(string name, int depreciationRate, int debtAccountId, int creditAccountId, string title)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotEmpty(title, nameof(title));
            Check.ZeroOrMore(depreciationRate, nameof(depreciationRate));

            if (depreciationRate > 100)
                throw new ArgumentOutOfRangeException(nameof(depreciationRate));

            Check.MoreThanZero(debtAccountId, nameof(debtAccountId));
            Check.MoreThanZero(creditAccountId, nameof(creditAccountId));

            Name = name;
            DepreciationRate = depreciationRate;
            AssetsTitle = title;

            if (DebtAccountId != debtAccountId)
            {
                DebtAccount = null;
                DebtAccountId = debtAccountId;
            }

            if (CreditAccountId != creditAccountId)
            {
                CreditAccount = null;
                CreditAccountId = creditAccountId;
            }
        }

        public void Modify(string name, int depreciationRate, AccountingManual debtAccount, AccountingManual creditAccount, string title)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotEmpty(title, nameof(title));
            Check.ZeroOrMore(depreciationRate, nameof(depreciationRate));

            if (depreciationRate > 100)
                throw new ArgumentOutOfRangeException(nameof(depreciationRate));

            Check.NotNull(debtAccount, nameof(debtAccount));
            Check.NotNull(creditAccount, nameof(creditAccount));


            Name = name;
            AssetsTitle = title;
            DepreciationRate = depreciationRate;
            DebtAccount = debtAccount;
            DebtAccountId = debtAccount.AccountingManualId;
            CreditAccount = creditAccount;
            CreditAccountId = creditAccount.AccountingManualId;
        }
    }
}