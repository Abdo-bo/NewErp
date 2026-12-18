using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Domain
{
    public class CanceledBondes : IReconcilable
    {
        public string BondNumber { get; private set; }
        [Key]
        public int CanceledBondesId { get; private set; }
        public int AccountingManualId { get; private set; }
        public AccountingManual AccountingManual { get; private set; }
        public DateTime Date { get; private set; }
        public int CreateBy { get; set; }
        public DateTime CancelDate { get; set; }
        //add by ali alherbade 26-09-2019
        public string Receiver { get; set; } // «”„ «·ÃÂ… 
        public decimal Value { get; set; }  // «·ﬁÌ„…
        public string ReasonForCancel{ get; set; } // ”»» «·«·€«¡
        public string Note { get; set; }
        //
        //public  ICollection<User> users { get; } = new HashSet<User>();

        public static CanceledBondes New(string bondNumber,
   int bankAccountId,
   DateTime date,
   decimal value,
   string reciver,
   string note/*,int creatBy,DateTime dateCreated*/)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));
            Check.IsValidDate(date, nameof(date));

            return new CanceledBondes()
            {
                AccountingManualId = bankAccountId,
                BondNumber = bondNumber,
                Date = date,
                Receiver = reciver,
                Value = value,
                Note = note,
                //add by ali alherbade 22-7-2019
                //CreateBy = creatBy,
                //DateCreated = dateCreated,
            };
        }
        public static CanceledBondes New(string bondNumber, 
            int bankAccountId, 
            DateTime date,
            DateTime cancelDate,
            decimal value,
            string reciver,
            string note/*,int creatBy,DateTime dateCreated*/)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));
            Check.IsValidDate(date, nameof(date));

            return new CanceledBondes()
            {
                AccountingManualId = bankAccountId,
                BondNumber = bondNumber,
                Date = date,
                Receiver = reciver,
                Value = value,
                Note = note,
                CancelDate = cancelDate,
                //add by ali alherbade 22-7-2019
                //CreateBy = creatBy,
                //DateCreated = dateCreated,
            };
        }
        public void Modify(string bondNumber,
          int bankAccountId,
          DateTime date,
          DateTime cancelDate,
          decimal value,
          string reciver,
          string note)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));
            Check.IsValidDate(date, nameof(date));
            
                BondNumber = bondNumber;
                Date = date;
                Receiver = reciver;
                Value = value;
                Note = note;
                CancelDate = cancelDate;
        }
        private CanceledBondes() { }
        //add by ali alherbade 27-07-2019
        //public CanseledType CanseledType { get; internal set; }
        //public void UpdateCanseledType(CanseledType reconciled)
        //{
        //    CanseledType = reconciled;
        //}
        //
        public DateTime DateFormatToString()
        {
            throw new NotImplementedException();
        }
        long IReconcilable.Id => CanceledBondesId;
        BondType IReconcilable.Type => BondType.Canceled;
        decimal IReconcilable.Value => 0;
        decimal IReconcilable.VirtualValue => 0;
        bool IReconcilable.IsReconciled => false;
        string IReconcilable.Receiver => null;
        string IReconcilable.Statement => null;
        void IReconcilable.UpdateReconciled(bool reconciled)
        {
            throw new Exception("cannot update canceled bondc");
        }

        void IReconcilable.UpdateBondNumber(string bondNumber)
        {
            throw new Exception("cannot update canceled bondc");
        }
    }
}