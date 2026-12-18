using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class AccountingExtensions
    {
        public static IEnumerable<AccountingManualGridRow> ToGrid(this IEnumerable<AccountingManual> accountingManuals)
           => accountingManuals.Select(a => new AccountingManualGridRow()
           {

               AccountingLevelId = a.AccountingLevelId,
               AccountingManualId = a.AccountingManualId,
               ManualName = a.Name,
               Number = a.Number,
           });
        public static IList<AccountingManualGridRow> ToList(this IEnumerable<AccountingManual> accountingManuals)
            => accountingManuals.Select(a => new AccountingManualGridRow()
            {
                AccountingManualId = a.AccountingManualId,
                ManualName = a.Name,
                Number = a.Number,
            }).ToList();
        public static IList<AccountingManualListItem> ToListAccounting(this IEnumerable<AccountingManual> accountingManuals)
            => accountingManuals.Select(a => new AccountingManualListItem()
            {
                AccountingManualId = a.AccountingManualId,
                ManualName = a.Name +"--" + a.Number,
            }).ToList();
        public static IEnumerable<CostCenterListItem> CostToList(this IEnumerable<CostCenter> centers)
          => centers.Select(d => new CostCenterListItem()
          {
              Name = d.Name,
              CostCenterId = d.CostCenterId,
          });
        public static IEnumerable<GovernmentBillSalaryGridRow> BillToGrid(this IEnumerable<GovernmentBillSalary> governmentBills
            , IEnumerable<AccountingManual> acc, IEnumerable<GovernmentBill> gBill)
           => governmentBills.Select(b => new GovernmentBillSalaryGridRow()
           {
               Number = b.Number,
               Date = b.Date.FormatToString(),
               BillId = b.GovernmentBillSalaryId,
               BillTitle=b.BillTitle,
               Deport=b.Deport,
               BondNumber = b.BondNumber.ToString(),
               Receiver = b.Receiver,
               CreditAccountingManualName = acc.FirstOrDefault(a=>a.AccountingManualId==b.CreditAccountId)?.Name,
               DebtAccountingManualName = acc.FirstOrDefault(a => a.AccountingManualId == b.DebtAccountId)?.Name,
               PaymentMethod = b.PaymentMethod,
               BillNumberAsString = b.BillNumberAsString ?? b.Number.ToString(),
                AdminApproval = b.AdminApproval,            // ÇÚÊãÇÏ ÇáãÏíÑ
                ReferencesApproval = b.ReferencesApproval,  // ÇÚÊãÇÏ ÇáãÑÇÌÚ   
                TreasuryApproval = b.TreasuryApproval,     // ÇÚÊãÇÏ ÇáÎÒíäÉ
                ApprovalString = b.AdminApproval == ApprovementType.Rejected ? "مرفوض من الادارة"
                               : b.ReferencesApproval == ApprovementType.Rejected ? "مرفوض من المراجع"
                               : b.TreasuryApproval == ApprovementType.Rejected ? "مرفوض من الخزينة"
                               : "",
               RejectedReason = b.RejectedReason,
               IsItDeleted= gBill.Any(g=>g?.GovernmentBillId==b?.GovernmentBillId),
           }).OrderBy(b => b.Date.ToDateTime());
        public static IEnumerable<GovernmentBillDetailFormGridRow> ToGridGBillDetail(this IEnumerable<GovernmentBillDetailSalary> gBillDetail, IEnumerable<AccountingManual> acc)
            => gBillDetail.Select(g => new GovernmentBillDetailFormGridRow()
            {
                DebtAccountId=g.DebtAccountId,                
               GovernmentBillDetailId=g.GovernmentBillDetailSalaryId,
               DebtAccountNumber = acc.FirstOrDefault(a => a.AccountingManualId == g.DebtAccountId)?.Number,
               DebtAccountName = acc.FirstOrDefault(a => a.AccountingManualId == g.DebtAccountId)?.Name+"--"+ acc.FirstOrDefault(a => a.AccountingManualId == g.DebtAccountId)?.Number,
               Statement=g.Statement,
                Name  = acc.FirstOrDefault(a => a.AccountingManualId == g.DebtAccountId)?.Name,
                Value=g.Value,
            });
        public static IEnumerable<EntryDetailGridRow> ToEntryGrid(this GovernmentBill governmentBill)
        {
            var list = new HashSet<EntryDetailGridRow>
            {
                new EntryDetailGridRow()
                {
                    DocumentNumber = governmentBill.Number.ToString(),
                    Notes = string.Empty,
                    AccountingManualName = governmentBill.CreditAccount?.Name,
                    //CostCenterName = governmentBill.CostCenter?.Name,
                    Credit = governmentBill.TotalValue,
                    Debt = 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = governmentBill.CreditAccountId,
                        //FatherAccountingLevelId = governmentBill.CreditAccount?.Parent?.AccountingLevelId ?? 0,
                       // FatherName = governmentBill.CreditAccount?.Parent?.Name,
                       // FatherNumber = governmentBill.CreditAccount?.Parent?.Number,
                       // FatherType = governmentBill.CreditAccount?.Parent?.DebtOrCredit ?? 0,
                       // GrandFatherAccountingLevelId = governmentBill.CreditAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                       // GrandFatherName = governmentBill.CreditAccount?.Parent?.Parent?.Name,
                        //GrandFatherNumber = governmentBill.CreditAccount?.Parent?.Parent?.Number,
                       // GrandFatherType = governmentBill.CreditAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.CreditAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.CreditAccount?.Name,
                        SonNumber = governmentBill.CreditAccount?.Number,
                        //Type =PaymentMethod.Bond ,
                    }
                },
                new EntryDetailGridRow()
                {
                    DocumentNumber = governmentBill.Number.ToString(),
                    Notes = string.Empty,
                    AccountingManualName = governmentBill.DebtAccount?.Name,
                    CostCenterName = governmentBill.DebtAccount?.Name,
                    Credit = 0,
                    Debt = governmentBill.Value,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = governmentBill.DebtAccountId,
                        //FatherAccountingLevelId = governmentBill.DebtAccount?.Parent?.AccountingLevelId ?? 0,
                        //FatherName = governmentBill.DebtAccount?.Parent?.Name,
                       // FatherNumber = governmentBill.DebtAccount?.Parent?.Number,
                        //FatherType = governmentBill.DebtAccount?.Parent?.DebtOrCredit ?? 0,
                        //GrandFatherAccountingLevelId = governmentBill.DebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        //GrandFatherName = governmentBill.DebtAccount?.Parent?.Parent?.Name,
                        //GrandFatherNumber = governmentBill.DebtAccount?.Parent?.Parent?.Number,
                        //GrandFatherType = governmentBill.DebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.DebtAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.DebtAccount?.Name,
                        SonNumber = governmentBill.DebtAccount?.Number,
                        //Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
                    }
                }
            };


            // التحقق من وجود ضريبة اذن صرف
            if (governmentBill.ExtraValue != null || governmentBill.ExtraDebtAccountId != null)
            {
                //return list;

                list.Add(new EntryDetailGridRow()
                {
                    DocumentNumber = governmentBill.Number.ToString(),
                    Notes = string.Empty,
                    AccountingManualName = governmentBill.ExtraDebtAccount?.Name,
                    //CostCenterName = governmentBill.CostCenter?.Name,
                    Credit = governmentBill.ExtraValue.Value < 0 ? 0 : governmentBill.ExtraValue.Value,
                   // Debt = governmentBill.ExtraValue.Value < 0 ? Math.Abs(governmentBill.ExtraValue.Value) : 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = (long)governmentBill.ExtraDebtAccountId,
                        //FatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.AccountingLevelId ?? 0,
                        //FatherName = governmentBill.ExtraDebtAccount?.Parent?.Name,
                        //FatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Number,
                        //FatherType = governmentBill.ExtraDebtAccount?.Parent?.DebtOrCredit ?? 0,
                        //GrandFatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        //GrandFatherName = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Name,
                        //GrandFatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Number,
                        //GrandFatherType = governmentBill.ExtraDebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.ExtraDebtAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.ExtraDebtAccount?.Name,
                        SonNumber = governmentBill.ExtraDebtAccount?.Number,
                        //Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
                    }
                });
            }
            // add by ali alherbade 12-10-2019
            //التحقق من وجود ضريبة دمغة
            if (governmentBill.StampTax != null || governmentBill.StampTaxAccountId != null)
            {  //return list;

                list.Add(new EntryDetailGridRow()
                {
                    DocumentNumber = governmentBill.Number.ToString(),
                    Notes = string.Empty,
                    AccountingManualName = governmentBill?.StampTaxAccount?.Name,
                    CostCenterName = governmentBill?.StampTaxAccount?.Name,
                    Credit = governmentBill?.StampTax.Value < 0 ? 0 : governmentBill.StampTax.Value,
                    //Debt = governmentBill?.StampTax.Value < 0 ? Math.Abs(governmentBill.StampTax.Value) : 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {

                        //
                        AccountingManualId = (long)governmentBill?.StampTaxAccountId,
                        //FatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.AccountingLevelId ?? 0,
                        //FatherName = governmentBill.StampTaxAccount?.Parent?.Name,
                        //FatherNumber = governmentBill.StampTaxAccount?.Parent?.Number,
                        //FatherType = governmentBill.StampTaxAccount?.Parent?.DebtOrCredit ?? 0,
                        //GrandFatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        //GrandFatherName = governmentBill.StampTaxAccount?.Parent?.Parent?.Name,
                        //GrandFatherNumber = governmentBill.StampTaxAccount?.Parent?.Parent?.Number,
                        //GrandFatherType = governmentBill.StampTaxAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.StampTaxAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.StampTaxAccount?.Name,
                        SonNumber = governmentBill.StampTaxAccount?.Number,
                        //Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
                    }
                });
            }


            return list;
        }

    }

}