using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Domain
{
    public class CanceledBondesTemp : IReconcilable,  ICloseable
    {
        [Key]
        public int CanceledBondesId { get; private set; }
        public int BankAccountId { get; private set; }
        public AccountingManual BankAccount { get; private set; }
        public string BondNumber { get; private set; }
        public DateTime Date { get; private set; }
        public int CreateBy { get; set; }
        public DateTime CancelDate { get; set; }
        public int? ReceiverAccountId { get; private set; }
        public string Receiver { get; set; } 
        public AccountingManual ReceiverAccount { get; private set; }
        public decimal Value { get; set; } 
        public string ReasonForCancel{ get; set; } 
        public string Note { get; set; }
        public string Statement { get; set; }
        public bool  Aprovel { get; set; }
        public bool IsClosed { get; private set; }
        public long? EntryId { get; private set; }
        public Entry Entry { get; internal set; }
        internal string EntryStatement => Statement + " - " + Receiver;


        public static CanceledBondesTemp New(string bondNumber, int bankAccountId, DateTime date,decimal value,string reciver, int? receiverAccountId,
            string note, string statement, DateTime dateCancel, string reasonForCancel)
        { 
           Check.NotEmpty(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));
            Check.IsValidDate(date, nameof(date));

            return new CanceledBondesTemp()
            {
                BankAccountId = bankAccountId,
                BondNumber = bondNumber,
                Date = date,
                Receiver = reciver,
                Value = value,
                Note=note,
                CancelDate = dateCancel,
                Statement=statement,
                ReceiverAccountId= receiverAccountId,
                ReasonForCancel=reasonForCancel,
            };
        }
        public void Modify(string bondNumber, int bankAccountId, DateTime date, decimal value, string reciver, int? receiverAccountId,
            string note, string statement, DateTime dateCancel, string reasonForCancel)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(bankAccountId, nameof(bankAccountId));

            BankAccountId = bankAccountId;
            BondNumber = bondNumber;
            Date = date;
            Receiver = reciver;
            Value = value;
            Note = note;
            CancelDate = dateCancel;
            Statement = statement;
            ReceiverAccountId = receiverAccountId;
            ReasonForCancel = reasonForCancel;
        }
        public void AprovelBond()
        {
            Aprovel = true;
        }

        public void Reopen(out long? entryToRemove)
        {
            entryToRemove = null;

            if (!IsClosed)
                return;

            IsClosed = false;

            if (EntryId == null)
                throw new Exception("Entry is not existed !");

            entryToRemove = EntryId;
        }

        public void Close(int entryNumber)//,int documentNumber)
        {
            Check.MoreThanZero(entryNumber, nameof(entryNumber));

            if (IsClosed)
                throw new Exception("Entry is already in closed ...");

            if (EntryId != null)
                throw new Exception("there is already an entry for this GovernmentCustody");

            if (IsClosed)
                return;

            Entry = new Entry()
            {
                Date = Date,
                IsDeported = false,
                Number = entryNumber,
                Statement = EntryStatement,
                Type = EntryType.CanceledBonde,
                EntryDetails =
                {
                    new EntryDetail()
                    {
                        AccountingManual = ReceiverAccount,
                        AccountingManualId = ReceiverAccountId.Value,
                        DocumentNumber = "",
                        Credit = Value,
                        Notes = Note,
                    },
                    new EntryDetail()
                    {
                        AccountingManual = BankAccount,
                        AccountingManualId = BankAccountId,
                        DocumentNumber = "",
                        Debt = Value,
                        Notes = "",
                    },
                }
            };


            IsClosed = true;

        }

        private CanceledBondesTemp() { }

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