using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using static Almotkaml.Accounting.Models.GovernmentBillFormModel;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class GovernmentBillExtensions
    {
        public static IEnumerable<ClosedBillGridRow> ToClosedBillGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new ClosedBillGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.GovernmentBillId,
                ToAccountingManualName = b.CreditAccount?.GetNumberWithName(),
                Type = PaymentMethod.Bond,
                IsDeported = b.Entry.IsDeported,
                Statement = b.Statement,
                TotalValue = b.TotalValue,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
            });

        public static IEnumerable<GovernmentBillGridRow> ToGrid(this IEnumerable<GovernmentBill> governmentBills)

            => governmentBills.Select(b => new GovernmentBillGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.GovernmentBillId,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                CreditAccountingManualName = b.CreditAccount?.Name,
                DebtAccountingManualName = b.DebtAccount?.Name,
                PaymentMethod = b.PaymentMethod,
                BillNumberAsString = b.BillNumberAsString ?? b.Number.ToString(),
                // add by ali alherbade 6-7-2019
                AdminApproval = b.AdminApproval,            // اعتماد المدير
                ReferencesApproval = b.ReferencesApproval,  // اعتماد المراجع   
                TreasuryApproval = b.TreasuryApproval,     // اعتماد الخزينة
                ApprovalString = b.AdminApproval == ApprovementType.rejected ? " مرفوض من الادارة"
                                : b.ReferencesApproval == ApprovementType.rejected ? " مرفوض من المراجع"
                                : b.TreasuryApproval == ApprovementType.rejected ? "مرفوض من الخزينة"
                                : "",
                RejectedReason = b.RejectedReason,
                

            }).OrderBy(b => b.Date.ToDateTime());
        public static IEnumerable<GovernmentBillDetailFormGridRow> ToGrid(this IEnumerable<GovernmentBillDetail> governmentBillDetails, IAuthorizationTransferRepository repository)
            => governmentBillDetails.Select(b => new GovernmentBillDetailFormGridRow()
            {
                Value = b.Value,
                Statement = b.Statement,
                DebtAccountName = b.DebtAccount?.Name,
                DebtAccountNumber = b.DebtAccount?.Number,
                GrandAccountName = b.DebtAccount?.Parent?.Name,
                GrandAccountNumber = b.DebtAccount?.Parent?.Number,
                GovernmentBillDetailId = b.GovernmentBillDetailId,
                TotalAuthorizationsToDate = b.AuthorizationId == null
                    ? 0
                    : repository.GetSpentBalanceForAccount(b.DebtAccountId, b.AuthorizationId.Value, b.GovernmentBill.Date.Year),
                TotalAuthorizedAmount = b.AuthorizationId == null
                    ? 0
                    : repository.GetNowBalaceForAccount(b.DebtAccountId, b.AuthorizationId.Value, b.GovernmentBill.Date.Year),

            }).OrderBy(b => b.GovernmentBillDetailId);

        public static IEnumerable<BillReportGridRow> ToReportGrid(this IEnumerable<GovernmentBill> governmentBills)
        {
            return governmentBills.Select(b => new BillReportGridRow()
            {
                Number = b.Number,
                Date = b.Date.FormatToString(),
                BillId = b.GovernmentBillId,
                BondNumber = b.BondNumber.ToString(),
                Receiver = b.Receiver,
                ToAccountingManualName = b.CreditAccount?.Name,
                ToAccountingManualNumber = b.CreditAccount?.Number,
            });
        }

        public static IEnumerable<EntryDetailGridRow> ToEntryGrid(this GovernmentBill governmentBill)
        {
            var list = new HashSet<EntryDetailGridRow>
            {
                new EntryDetailGridRow()
                {
                    DocumentNumber = governmentBill.Number.ToString(),
                    Notes = string.Empty,
                    AccountingManualName = governmentBill.CreditAccount?.Name,
                    CostCenterName = governmentBill.CostCenter?.Name,
                    Credit = governmentBill.TotalValue,
                    Debt = 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = governmentBill.CreditAccountId,
                        FatherAccountingLevelId = governmentBill.CreditAccount?.Parent?.AccountingLevelId ?? 0,
                        FatherName = governmentBill.CreditAccount?.Parent?.Name,
                        FatherNumber = governmentBill.CreditAccount?.Parent?.Number,
                        FatherType = governmentBill.CreditAccount?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId =
                            governmentBill.CreditAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = governmentBill.CreditAccount?.Parent?.Parent?.Name,
                        GrandFatherNumber = governmentBill.CreditAccount?.Parent?.Parent?.Number,
                        GrandFatherType = governmentBill.CreditAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.CreditAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.CreditAccount?.Name,
                        SonNumber = governmentBill.CreditAccount?.Number,
                        Type =
                            governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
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
                        FatherAccountingLevelId = governmentBill.DebtAccount?.Parent?.AccountingLevelId ?? 0,
                        FatherName = governmentBill.DebtAccount?.Parent?.Name,
                        FatherNumber = governmentBill.DebtAccount?.Parent?.Number,
                        FatherType = governmentBill.DebtAccount?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId =
                            governmentBill.DebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = governmentBill.DebtAccount?.Parent?.Parent?.Name,
                        GrandFatherNumber = governmentBill.DebtAccount?.Parent?.Parent?.Number,
                        GrandFatherType = governmentBill.DebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.DebtAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.DebtAccount?.Name,
                        SonNumber = governmentBill.DebtAccount?.Number,
                        Type =
                            governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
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
                    CostCenterName = governmentBill.CostCenter?.Name,
                    Credit = governmentBill.ExtraValue.Value < 0 ? 0 : governmentBill.ExtraValue.Value,
                    Debt = governmentBill.ExtraValue.Value < 0 ? Math.Abs(governmentBill.ExtraValue.Value) : 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {
                        AccountingManualId = (long)governmentBill.ExtraDebtAccountId,
                        FatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.AccountingLevelId ?? 0,
                        FatherName = governmentBill.ExtraDebtAccount?.Parent?.Name,
                        FatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Number,
                        FatherType = governmentBill.ExtraDebtAccount?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Name,
                        GrandFatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Number,
                        GrandFatherType = governmentBill.ExtraDebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.ExtraDebtAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.ExtraDebtAccount?.Name,
                        SonNumber = governmentBill.ExtraDebtAccount?.Number,
                        Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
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
                    Debt = governmentBill?.StampTax.Value < 0 ? Math.Abs(governmentBill.StampTax.Value) : 0,
                    EntryDetailId = 0,
                    IsDeported = false,
                    InfoReport = new InfoReport()
                    {

                        //
                        AccountingManualId = (long)governmentBill?.StampTaxAccountId,
                        FatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.AccountingLevelId ?? 0,
                        FatherName = governmentBill.StampTaxAccount?.Parent?.Name,
                        FatherNumber = governmentBill.StampTaxAccount?.Parent?.Number,
                        FatherType = governmentBill.StampTaxAccount?.Parent?.DebtOrCredit ?? 0,
                        GrandFatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
                        GrandFatherName = governmentBill.StampTaxAccount?.Parent?.Parent?.Name,
                        GrandFatherNumber = governmentBill.StampTaxAccount?.Parent?.Parent?.Number,
                        GrandFatherType = governmentBill.StampTaxAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
                        SonAccountingLevelId = governmentBill.StampTaxAccount?.AccountingLevelId ?? 0,
                        SonName = governmentBill.StampTaxAccount?.Name,
                        SonNumber = governmentBill.StampTaxAccount?.Number,
                        Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
                    }
                });
            }


            return list;
        }

        //public static IEnumerable<EntryDetailGridRow> ToEntryGrid(this GovernmentBill governmentBill)
        //{
        //    //var list = new HashSet<EntryDetailGridRow>();
        //    var list = governmentBill.GovernmentBillDetails
        //        .Select(d => new EntryDetailGridRow()
        //        {
        //            DocumentNumber = d.GovernmentBill?.Number.ToString(),
        //            //Notes = d.Note,
        //            Debt = d.Value < 0 ? 0 : d.Value,
        //            Credit = d.Value < 0 ? Math.Abs(d.Value) : 0,
        //            AccountingManualName = d.DebtAccount?.Name,
        //            EntryDetailId = d.GovernmentBillDetailId,
        //            IsDeported = false,
        //            CostCenterName = d.GovernmentBill?.CostCenter?.Name,
        //            InfoReport = new InfoReport()
        //            {
        //                AccountingManualId = d.DebtAccountId,
        //                FatherAccountingLevelId = d.DebtAccount?.Parent?.AccountingLevelId ?? 0,
        //                FatherName = d.DebtAccount?.Parent?.Name,
        //                FatherNumber = d.DebtAccount?.Parent?.Number,
        //                FatherType = d.DebtAccount?.Parent?.DebtOrCredit ?? 0,
        //                GrandFatherAccountingLevelId =
        //                    d.DebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
        //                GrandFatherName = d.DebtAccount?.Parent?.Parent?.Name,
        //                GrandFatherNumber = d.DebtAccount?.Parent?.Parent?.Number,
        //                GrandFatherType = d.DebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
        //                SonAccountingLevelId = d.DebtAccount?.AccountingLevelId ?? 0,
        //                SonName = d.DebtAccount?.Name,
        //                SonNumber = d.DebtAccount?.Number,
        //                Type = EntryType.Custody,
        //            },
        //            AuthorizationNumber = d.Authorization?.Number,
        //            //TotalAuthorizationsToDate = d.AuthorizationId == null
        //            //? 0
        //            //: repository.GetSpentBalanceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
        //            //TotalAuthorizedAmount = d.AuthorizationId == null
        //            //? 0
        //            //: repository.GetNowBalaceForAccount(d.DebtAccountId, d.AuthorizationId.Value, d.GovernmentCustody.Date.Year),
        //        }).ToList();

        //    var total = governmentBill.GovernmentBillDetails.Sum(d => d.Value);


        //    list.Add(new EntryDetailGridRow()
        //    {
        //        DocumentNumber = governmentBill.Number.ToString(),
        //        Notes = string.Empty,
        //        AccountingManualName = governmentBill.CreditAccount?.Name,
        //        CostCenterName = governmentBill.CostCenter?.Name,
        //        Credit = governmentBill.TotalValue,
        //        Debt = 0,
        //        EntryDetailId = 0,
        //        IsDeported = false,
        //        InfoReport = new InfoReport()
        //        {
        //            AccountingManualId = governmentBill.CreditAccountId,
        //            FatherAccountingLevelId = governmentBill.CreditAccount?.Parent?.AccountingLevelId ?? 0,
        //            FatherName = governmentBill.CreditAccount?.Parent?.Name,
        //            FatherNumber = governmentBill.CreditAccount?.Parent?.Number,
        //            FatherType = governmentBill.CreditAccount?.Parent?.DebtOrCredit ?? 0,
        //            GrandFatherAccountingLevelId =
        //                    governmentBill.CreditAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
        //            GrandFatherName = governmentBill.CreditAccount?.Parent?.Parent?.Name,
        //            GrandFatherNumber = governmentBill.CreditAccount?.Parent?.Parent?.Number,
        //            GrandFatherType = governmentBill.CreditAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
        //            SonAccountingLevelId = governmentBill.CreditAccount?.AccountingLevelId ?? 0,
        //            SonName = governmentBill.CreditAccount?.Name,
        //            SonNumber = governmentBill.CreditAccount?.Number,
        //            Type =
        //                    governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
        //        }
        //    });
        //    //list.Add(new EntryDetailGridRow()
        //    //{
        //    //    DocumentNumber = governmentBill.Number.ToString(),
        //    //    Notes = string.Empty,
        //    //    AccountingManualName = governmentBill.DebtAccount?.Name,
        //    //    CostCenterName = governmentBill.DebtAccount?.Name,
        //    //    Credit = 0,
        //    //    Debt = governmentBill.Value,
        //    //    EntryDetailId = 0,
        //    //    IsDeported = false,
        //    //    InfoReport = new InfoReport()
        //    //    {
        //    //        AccountingManualId = governmentBill.DebtAccountId,
        //    //        FatherAccountingLevelId = governmentBill.DebtAccount?.Parent?.AccountingLevelId ?? 0,
        //    //        FatherName = governmentBill.DebtAccount?.Parent?.Name,
        //    //        FatherNumber = governmentBill.DebtAccount?.Parent?.Number,
        //    //        FatherType = governmentBill.DebtAccount?.Parent?.DebtOrCredit ?? 0,
        //    //        GrandFatherAccountingLevelId =
        //    //           governmentBill.DebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
        //    //        GrandFatherName = governmentBill.DebtAccount?.Parent?.Parent?.Name,
        //    //        GrandFatherNumber = governmentBill.DebtAccount?.Parent?.Parent?.Number,
        //    //        GrandFatherType = governmentBill.DebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
        //    //        SonAccountingLevelId = governmentBill.DebtAccount?.AccountingLevelId ?? 0,
        //    //        SonName = governmentBill.DebtAccount?.Name,
        //    //        SonNumber = governmentBill.DebtAccount?.Number,
        //    //        Type =
        //    //           governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
        //    //    }
        //    //});


        //    // التحقق من وجود ضريبة اذن صرف
        //    if (governmentBill.ExtraValue != null || governmentBill.ExtraDebtAccountId != null)
        //    {
        //        //return list;

        //        list.Add(new EntryDetailGridRow()
        //        {
        //            DocumentNumber = governmentBill.Number.ToString(),
        //            Notes = string.Empty,
        //            AccountingManualName = governmentBill.ExtraDebtAccount?.Name,
        //            CostCenterName = governmentBill.CostCenter?.Name,
        //            Credit = governmentBill.ExtraValue.Value < 0 ? 0 : governmentBill.ExtraValue.Value,
        //            Debt = governmentBill.ExtraValue.Value < 0 ? Math.Abs(governmentBill.ExtraValue.Value) : 0,
        //            EntryDetailId = 0,
        //            IsDeported = false,
        //            InfoReport = new InfoReport()
        //            {
        //                AccountingManualId = (long)governmentBill.ExtraDebtAccountId,
        //                FatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.AccountingLevelId ?? 0,
        //                FatherName = governmentBill.ExtraDebtAccount?.Parent?.Name,
        //                FatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Number,
        //                FatherType = governmentBill.ExtraDebtAccount?.Parent?.DebtOrCredit ?? 0,
        //                GrandFatherAccountingLevelId = governmentBill.ExtraDebtAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
        //                GrandFatherName = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Name,
        //                GrandFatherNumber = governmentBill.ExtraDebtAccount?.Parent?.Parent?.Number,
        //                GrandFatherType = governmentBill.ExtraDebtAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
        //                SonAccountingLevelId = governmentBill.ExtraDebtAccount?.AccountingLevelId ?? 0,
        //                SonName = governmentBill.ExtraDebtAccount?.Name,
        //                SonNumber = governmentBill.ExtraDebtAccount?.Number,
        //                Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
        //            }
        //        });
        //    }
        //    // add by ali alherbade 12-10-2019
        //    //التحقق من وجود ضريبة دمغة
        //    if (governmentBill.StampTax != null || governmentBill.StampTaxAccountId != null)
        //    {  //return list;

        //        list.Add(new EntryDetailGridRow()
        //        {
        //            DocumentNumber = governmentBill.Number.ToString(),
        //            Notes = string.Empty,
        //            AccountingManualName = governmentBill?.StampTaxAccount?.Name,
        //            CostCenterName = governmentBill?.StampTaxAccount?.Name,
        //            Credit = governmentBill?.StampTax.Value < 0 ? 0 : governmentBill.StampTax.Value,
        //            Debt = governmentBill?.StampTax.Value < 0 ? Math.Abs(governmentBill.StampTax.Value) : 0,
        //            EntryDetailId = 0,
        //            IsDeported = false,
        //            InfoReport = new InfoReport()
        //            {

        //                //
        //                AccountingManualId = (long)governmentBill?.StampTaxAccountId,
        //                FatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.AccountingLevelId ?? 0,
        //                FatherName = governmentBill.StampTaxAccount?.Parent?.Name,
        //                FatherNumber = governmentBill.StampTaxAccount?.Parent?.Number,
        //                FatherType = governmentBill.StampTaxAccount?.Parent?.DebtOrCredit ?? 0,
        //                GrandFatherAccountingLevelId = governmentBill.StampTaxAccount?.Parent?.Parent?.AccountingLevelId ?? 0,
        //                GrandFatherName = governmentBill.StampTaxAccount?.Parent?.Parent?.Name,
        //                GrandFatherNumber = governmentBill.StampTaxAccount?.Parent?.Parent?.Number,
        //                GrandFatherType = governmentBill.StampTaxAccount?.Parent?.Parent?.DebtOrCredit ?? 0,
        //                SonAccountingLevelId = governmentBill.StampTaxAccount?.AccountingLevelId ?? 0,
        //                SonName = governmentBill.StampTaxAccount?.Name,
        //                SonNumber = governmentBill.StampTaxAccount?.Number,
        //                Type = governmentBill.PaymentMethod == PaymentMethod.Bond ? EntryType.BillBond : EntryType.BillCash,
        //            }
        //        });
        //    }


        //    return list;
        //}

        public static IEnumerable<ArchiveGridRow> ToArchiveGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(b => new ArchiveGridRow()
            {
                DocID = b.GovernmentBillId,
                Date = b.Date.FormatToString(),
                CreditAccountingManualName = b.CreditAccount?.Name,
                DebtAccountingManualName = b.DebtAccount?.Name,
                EntryNumber = b.Number.ToString().Ellipsis(),
                Note = b.Statement,
                DocType = DocumentsType.Bills,
            });

    }
}