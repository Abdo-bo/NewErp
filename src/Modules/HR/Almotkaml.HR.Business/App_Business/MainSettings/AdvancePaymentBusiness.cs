using Almotkaml.Extensions;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.HR.Abstraction;
using Almotkaml.Resources;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AdvancePaymentBusiness : Business, IAdvancePaymentBusiness
    {
        public AdvancePaymentBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.AdvancePayment && permission;

        public AdvancePaymentModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Create))
                return Null<AdvancePaymentModel>(RequestState.NoPermission);

            return new AdvancePaymentModel()
            {
                AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums(),
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                CanCreate = ApplicationUser.Permissions.AdvancePayment_Create,
                CanEdit = ApplicationUser.Permissions.AdvancePayment_Edit,
                CanDelete = ApplicationUser.Permissions.AdvancePayment_Delete,
                AdvancePaymentGrid = UnitOfWork.AdvancePayments.GetAdvancePaymentByEmployeeId(0).ToGrid(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
            };
        }

        public bool Delete(AdvancePaymentModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Delete))
                return Fail(RequestState.NoPermission);

            if (model.AdvancePaymentDetailsId <= 0)
                return Fail(RequestState.BadRequest);

            var aPDetails = UnitOfWork.AdvancePaymentDetails.Find(model.AdvancePaymentDetailsId);

            if (aPDetails == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.AdvancePaymentDetails.Remove(aPDetails);
            if (!UnitOfWork.TryComplete(n => n.AdvancePayment_Delete, "قام بحذف سلفه"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        public bool Delete(int Id)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Delete))
                return Fail(RequestState.NoPermission);

            if (Id <= 0)
                return Fail(RequestState.BadRequest);

            var advancePayment = UnitOfWork.AdvancePayments.Find(Id);
            if (advancePayment == null)
                return Fail(RequestState.NotFound);
            var advancePaymentDetails = UnitOfWork.AdvancePayments.Find(Id).AdvancePaymentDetails;
            if (advancePaymentDetails != null)
            {
                foreach (var advancePD in advancePaymentDetails)
                {
                    UnitOfWork.AdvancePaymentDetails.Remove(advancePD);
                }
            }
            UnitOfWork.AdvancePayments.Remove(advancePayment);
            if (!UnitOfWork.TryComplete(n => n.AdvancePayment_Delete, "قام بحذف سلفه"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        public bool Edit(AdvancePaymentModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Edit))
                return Fail(RequestState.NoPermission);

            if (model.RepaymentStatus != true)
            {              

                if (model.AdvancePaymentId <= 0)
                    return Fail(RequestState.BadRequest);
                var advancePayment = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId);
                if (advancePayment == null)
                    return Fail(RequestState.NotFound);
                //***حذف كامل الأقساط******
                var advancePaymentDetails = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AdvancePaymentDetails;
                if (advancePaymentDetails != null)
                {
                    foreach (var advancePD in advancePaymentDetails)
                    {
                        UnitOfWork.AdvancePaymentDetails.Remove(advancePD);
                    }
                    UnitOfWork.Complete(n => n.AdvancePayment_Delete, "قام بحذف أقساط سلفة");
                }
                //***التعديل أصل السلفة******
                advancePayment.Modify(model.Value, model.Value, model.InstallmentValue, model.DeductionDate.ToDateTime(), model.IsInside
                , model.Date.ToDateTime(), model.AdvanseNameID);
                //***إضافة الأقساط بعد التعديل***********
                var AllSalaries = UnitOfWork.Salaries.GetAll().ToList().OrderBy(s => s.MonthDate).Where(e => e.EmployeeId == model.EmployeeId);
                var advancePayments = UnitOfWork.AdvancePayments.GetAll().ToList().Where(e => e.AdvancePaymentId == model.AdvancePaymentId);
                var AdvancePaymentDetailsFirstInsert = UnitOfWork.AdvancePaymentDetails.GetAll().Where(w => w.AdvancePaymentId == model.AdvancePaymentId);
                if (AdvancePaymentDetailsFirstInsert.Count() == 0)
                {
                    foreach (var advanceP in advancePayments)
                    {
                        decimal salaryEmp = 0;
                        foreach (var salary in AllSalaries.Where(s => s.EmployeeId == advanceP.EmployeeId && s.MonthDate >= (new DateTime(advanceP.DeductionDate.Year, advanceP.DeductionDate.Month, 1)))) //advanceP.DeductionDate.Month && s.MonthDate.Year >= advanceP.DeductionDate.Year))
                        {
                            if (!model.SalaryMonthsListItem.Any(s => s.Date.ToDateTime().Date == salary.MonthDate.Date))//!!الشهور التي تم فيها تجميد السلف
                            {
                                var advancePaymentDetailsDomain = salary.AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == salary.SalaryId && e.MonthDate == salary.MonthDate && e.AdvancePaymentId == advanceP.AdvancePaymentId);
                                if (advancePaymentDetailsDomain == null)
                                {
                                    decimal APDetails = decimal.Parse(string.Format("{0:0.000}", decimal.Parse(string.Format("{0:0.000}", (advanceP.InstallmentValue * 1000) / 1000)) > (advanceP.AllValue - salaryEmp) ? (advanceP.AllValue - salaryEmp) <= 0 ? 0 : (advanceP.AllValue - salaryEmp) : decimal.Parse(string.Format("{0:0.000}", advanceP.InstallmentValue))));
                                    salary.Update(salary, advanceP, APDetails);
                                    salaryEmp += advanceP.InstallmentValue;
                                }
                            }
                        }
                    }

                    DateTime date1 = AllSalaries.FirstOrDefault().MonthDate;
                    DateTime date2 = advancePayments.FirstOrDefault().DeductionDate;
                    if (date1 > date2)
                    {
                        long aPDetailsSalaryId = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().SalaryId;
                        DateTime monthDate = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().MonthDate;
                        if (aPDetailsSalaryId == null) aPDetailsSalaryId = UnitOfWork.AdvancePayments.GetAdvancePaymentById(model.AdvancePaymentId).AdvancePaymentDetails.LastOrDefault().SalaryId;//.GetAdvancePaymentDetailsById(model.AdvancePaymentId);
                        var countMonth = model.SalaryMonthsListItem.ToList().Count > 0 ? CountWithoutFrozenMonths(date2, date1, model.SalaryMonthsListItem.ToList()) : ((date1.Year - date2.Year) * 12) + date1.Month - date2.Month;

                        var paymentValue = (advancePayments.FirstOrDefault().InstallmentValue * countMonth);

                        var aPDetails = AdvancePaymentDetails.New(model.AdvancePaymentId, 0, monthDate, 0, IsFrozen.IsNotFrozen, aPDetailsSalaryId,
                        paymentValue, model.PaymentType, true, model.WithADiscount, date2,
                        model.BankBranchId ?? 0, model.BondNumber, model.CheckNumber);
                        UnitOfWork.AdvancePaymentDetails.Add(aPDetails);

                        UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة أقساط سلفة");

                        var val1 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.Value);
                        var val2 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.PaymentValue);
                        var val3 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId && a.MonthDate == monthDate).Sum(a => a.Value);
                        var val4 = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AllValue;

                        decimal val = val4 - (val1 + val2 - val3);
                        var aPDetailsDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AdvancePaymentDetails.Where(a => a.MonthDate == monthDate && a.Repayment == false).FirstOrDefault();
                        aPDetailsDomain.Modify(val < val3 ? val : val3);
                        var advancePaymentDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId);
                        advancePaymentDomain.Repayment = val <= 0 ? true : false;
                    }


                    model.RepaymentStatusNote = date1 > date2 ? "تم التعديل بنجاح . . تم تسديد قيمة فارق المرتبات السابقة من السلفة" : "تم التعديل بنجاح";
                }

                //var advancePaymentDetails = advancePayment.AdvancePaymentDetails.Where(a => a.Salary.IsClose == false).FirstOrDefault();
                //advancePayment.Modify(model.Value, model.Value, model.InstallmentValue, model.DeductionDate.ToDateTime(), model.IsInside
                //, model.Date.ToDateTime(), model.AdvanseNameID);
                //if (advancePaymentDetails == null)
                //{
                //    long aPDetailsSalaryId = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().SalaryId;
                //    DateTime monthDate = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().MonthDate;

                //    if (aPDetailsSalaryId == null)
                //    {
                //        aPDetailsSalaryId = UnitOfWork.AdvancePayments.GetAdvancePaymentById(model.AdvancePaymentId).AdvancePaymentDetails.LastOrDefault().SalaryId;//.GetAdvancePaymentDetailsById(model.AdvancePaymentId);
                //        monthDate = UnitOfWork.AdvancePayments.GetAdvancePaymentById(model.AdvancePaymentId).AdvancePaymentDetails.LastOrDefault().MonthDate;
                //    }
                //    var aPDetails = AdvancePaymentDetails.New(model.AdvancePaymentId, model.InstallmentValue, monthDate, 0, 0, aPDetailsSalaryId,
                //                      model.PaymentValue, model.PaymentType, false, false, model.PaymentDate.ToDateTime(),
                //                      model.BankBranchId ?? 0, model.BondNumber, model.CheckNumber);

                //    advancePayment.AdvancePaymentDetails.Add(aPDetails);
                //}
                //else advancePayment.Modify(advancePaymentDetails, model.IsFrozen);
            }
            else
            {

                if (model.AdvancePaymentDetailsId <= 0)
                    return Fail(RequestState.BadRequest);
                var advancePaymentDetails = UnitOfWork.AdvancePaymentDetails.Find(model.AdvancePaymentDetailsId);
                if (advancePaymentDetails == null)
                    return Fail(RequestState.NotFound);


                advancePaymentDetails.Modify(model.AdvancePaymentId, 0, advancePaymentDetails.MonthDate
                    , advancePaymentDetails.IsTemporary, advancePaymentDetails.IsFrozen, advancePaymentDetails.SalaryId,
                    model.PaymentValue, model.PaymentType, true, model.WithADiscount, model.PaymentDate.ToDateTime(), Convert.ToInt32(model.BankBranchId ?? 0), model.BondNumber, model.CheckNumber);

                UnitOfWork.Complete(n => n.AdvancePayment_Edit, "قام بالتحديث على بيانات سلفه");

                DateTime monthDate = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().MonthDate;
                var val1 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.Value);
                var val2 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.PaymentValue);
                var val3 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId && a.MonthDate == monthDate).Sum(a => a.Value);
                var val4 = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AllValue;

                decimal val = val4 - (val1 + val2 - val3);
                var aPDetailsDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AdvancePaymentDetails.Where(a => a.MonthDate == monthDate && a.Repayment == false).FirstOrDefault();
                aPDetailsDomain.Modify(val < val3 ? val : val3);
                var advancePaymentDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId);
                advancePaymentDomain.Repayment = val <= 0 ? true : false;
            }



            UnitOfWork.Complete(n => n.AdvancePayment_Edit, "قام بالتحديث على بيانات سلفه");
            Clear2(model);
            return SuccessEdit();
        }

        public bool Create(AdvancePaymentModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Create))
                return Fail(RequestState.NoPermission);


            if (model.RepaymentStatus != true)
            {
                if (UnitOfWork.AdvancePayments.AdvanceIsExisted(model.AdvanseNameID, model.EmployeeId))
                {
                    ModelState.AddError("", "السلفة موجودة مسبقاً ولم تسدد بعد!!");
                    return false;
                }
                var advancePayment = AdvancePayment.New(model.EmployeeId, model.Value, model.InstallmentValue, model.DeductionDate.ToDateTime()
                                                    , model.IsInside, model.Date.ToDateTime(), model.AdvanseNameID, false);
                UnitOfWork.AdvancePayments.Add(advancePayment);
                UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة سلفة");
                //*******إضافة تفاصيل السلف لـ أول مرة************
                var AllSalaries = UnitOfWork.Salaries.GetAll().ToList().OrderBy(s => s.MonthDate).Where(e => e.EmployeeId == model.EmployeeId);
                var advancePayments = UnitOfWork.AdvancePayments.GetAll().ToList().Where(e => e.AdvancePaymentId == advancePayment.AdvancePaymentId);
                var advancePaymentDetailsGrid = new List<AdvancePaymentDetails>();
                var AdvancePaymentDetailsFirstInsert = UnitOfWork.AdvancePaymentDetails.GetAll().Where(w => w.AdvancePaymentId == advancePayment.AdvancePaymentId);
                if (AdvancePaymentDetailsFirstInsert.Count() == 0)
                {
                    foreach (var advanceP in advancePayments)
                    {
                        decimal salaryEmp = 0;
                        foreach (var salary in AllSalaries.Where(s => s.EmployeeId == advanceP.EmployeeId && s.MonthDate >= (new DateTime(advanceP.DeductionDate.Year, advanceP.DeductionDate.Month, 1)))) //advanceP.DeductionDate.Month && s.MonthDate.Year >= advanceP.DeductionDate.Year))
                        {
                            if (!model.SalaryMonthsListItem.Any(s => s.Date.ToDateTime().Date == salary.MonthDate.Date))//!!الشهور التي تم فيها تجميد السلف
                            {
                                var advancePaymentDetails = salary.AdvancePaymentDetails.FirstOrDefault(e => e.SalaryId == salary.SalaryId && e.MonthDate == salary.MonthDate && e.AdvancePaymentId == advanceP.AdvancePaymentId);
                                if (advancePaymentDetails == null)
                                {
                                    decimal APDetails = decimal.Parse(string.Format("{0:0.000}", decimal.Parse(string.Format("{0:0.000}", (advanceP.InstallmentValue * 1000) / 1000)) > (advanceP.AllValue - salaryEmp) ? (advanceP.AllValue - salaryEmp) <= 0 ? 0 : (advanceP.AllValue - salaryEmp) : decimal.Parse(string.Format("{0:0.000}", advanceP.InstallmentValue))));
                                    salary.Update(salary, advanceP, APDetails);
                                    salaryEmp += advanceP.InstallmentValue;
                                }
                            }
                        }
                    }

                    DateTime date1 = AllSalaries.FirstOrDefault().MonthDate;
                    DateTime date2 = advancePayments.FirstOrDefault().DeductionDate;
                    if (date1 > date2)
                    {
                        long aPDetailsSalaryId = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().SalaryId;
                        DateTime monthDate = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().MonthDate;
                        if (aPDetailsSalaryId == null) aPDetailsSalaryId = UnitOfWork.AdvancePayments.GetAdvancePaymentById(model.AdvancePaymentId).AdvancePaymentDetails.LastOrDefault().SalaryId;//.GetAdvancePaymentDetailsById(model.AdvancePaymentId);
                        var countMonth = model.SalaryMonthsListItem.ToList().Count > 0 ? CountWithoutFrozenMonths(date2, date1, model.SalaryMonthsListItem.ToList()) : ((date1.Year - date2.Year) * 12) + date1.Month - date2.Month;

                        var paymentValue = (advancePayments.FirstOrDefault().InstallmentValue * countMonth);

                        var aPDetails = AdvancePaymentDetails.New(advancePayment.AdvancePaymentId, 0, monthDate, 0, IsFrozen.IsNotFrozen, aPDetailsSalaryId,
                        paymentValue, model.PaymentType, true, model.WithADiscount, date2,
                        model.BankBranchId ?? 0, model.BondNumber, model.CheckNumber);
                        UnitOfWork.AdvancePaymentDetails.Add(aPDetails);

                        UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة سلفة");
                        var val1 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == advancePayment.AdvancePaymentId).Sum(a => a.Value);
                        var val2 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == advancePayment.AdvancePaymentId).Sum(a => a.PaymentValue);
                        var val3 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == advancePayment.AdvancePaymentId && a.MonthDate == monthDate).Sum(a => a.Value);
                        var val4 = UnitOfWork.AdvancePayments.Find(advancePayment.AdvancePaymentId).AllValue;

                        decimal val = val4 - (val1 + val2 - val3);
                        var aPDetailsDomain = UnitOfWork.AdvancePayments.Find(advancePayment.AdvancePaymentId).AdvancePaymentDetails.Where(a => a.MonthDate == monthDate && a.Repayment == false).FirstOrDefault();
                        aPDetailsDomain.Modify(val < val3 ? val : val3);
                        var advancePaymentDomain = UnitOfWork.AdvancePayments.Find(advancePayment.AdvancePaymentId);
                        advancePaymentDomain.Repayment = val <= 0 ? true : false;
                    }

                    model.RepaymentStatusNote = date1 > date2 ? "تمت الإضافة بنجاح . . تم تسديد قيمة فارق المرتبات السابقة من السلفة" : "تم الإضافة بنجاح";

                }
            }
            else
            {
                long aPDetailsSalaryId = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().SalaryId;
                DateTime monthDate = UnitOfWork.Salaries.GetOpenedSalary().Where(s => s.EmployeeId == model.EmployeeId).LastOrDefault().MonthDate;
                if (aPDetailsSalaryId == null) aPDetailsSalaryId = UnitOfWork.AdvancePayments.GetAdvancePaymentById(model.AdvancePaymentId).AdvancePaymentDetails.LastOrDefault().SalaryId;//.GetAdvancePaymentDetailsById(model.AdvancePaymentId);

                var aPDetails = AdvancePaymentDetails.New(model.AdvancePaymentId, 0, monthDate, 0, IsFrozen.IsNotFrozen, aPDetailsSalaryId,
                                        model.PaymentValue, model.PaymentType, true, model.WithADiscount, model.PaymentDate.ToDateTime(),
                                        model.BankBranchId ?? 0, model.BondNumber, model.CheckNumber);
                UnitOfWork.AdvancePaymentDetails.Add(aPDetails);
                UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة سلفة");

                var val1 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.Value);
                var val2 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId).Sum(a => a.PaymentValue);
                var val3 = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId && a.AdvancePaymentId == model.AdvancePaymentId && a.MonthDate == monthDate).Sum(a => a.Value);
                var val4 = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AllValue;

                decimal val = val4 - (val1 + val2 - val3);
                var aPDetailsDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId).AdvancePaymentDetails.Where(a => a.MonthDate == monthDate && a.Repayment == false).FirstOrDefault();
                aPDetailsDomain.Modify(val < val3 ? val : val3);
                var advancePaymentDomain = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId);
                advancePaymentDomain.Repayment = val <= 0 ? true : false;

            }

            UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة سلفة");
            Clear(model);
            Clear2(model);
            return SuccessCreate();
        }

        public bool Select(AdvancePaymentModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Edit))
                return Fail(RequestState.NoPermission);
            if (model.AdvancePaymentId <= 0)
                return Fail(RequestState.BadRequest);
            if (model.RepaymentStatus == true)
            {
                var advancePaymentDetails = UnitOfWork.AdvancePaymentDetails.Find(model.AdvancePaymentDetailsId);

                if (advancePaymentDetails == null)
                    return Fail(RequestState.NotFound);

                var advancePayment = UnitOfWork.AdvancePayments.GetAdvancePaymentById(advancePaymentDetails.AdvancePaymentId);
                var repayment = advancePaymentDetails.PaymentValue;
                //************************************************************
                var aPDetails = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePaymentDetails.AdvancePaymentId); //advancePayment.AdvancePaymentDetails.Where(a=>a.Salary.IsClose==false).FirstOrDefault();
                var advancePaymentGrid = new HashSet<AdvancePaymentGridRow>();
                var advancePaymentDetailsGrid = new HashSet<AdvancePaymentDetailsGridRow>();
                if (aPDetails.Count() > 0)
                {
                    foreach (var ls in aPDetails)
                    {
                        var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayment.DeductionDate).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
                        var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
                        var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();

                        //****************************************
                        var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                        var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                        //****************************************

                        var row = new AdvancePaymentDetailsGridRow()
                        {
                            AdvancePaymentDetailstId = ls.AdvancePaymentDetailsId,
                            AdvancePaymentId = ls.AdvancePaymentId,
                            EmployeeID = advancePayment.EmployeeId,
                            DeductionDate = advancePayment.DeductionDate.FormatToString(),
                            EmployeeName = advancePayment.Employee.GetFullName(),
                            PremiumName = advancePayment.Premium.Name,
                            AllValue = advancePayment.AllValue,
                            Value = advancePayment.AllValue - (empSalary - empSalary2), //row.Value,
                            InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - empSalary) ? (advancePayment.AllValue - empSalary) <= 0 ? 0 : (advancePayment.AllValue - empSalary) : advancePayment.InstallmentValue,
                            MonthDate = ls.MonthDate.FormatToString(),
                            PaymentType = ls.PaymentType,
                            PaymentValue = ls.PaymentValue,
                            PaymentDate = ls.PaymentDate.FormatToString(),
                            WithADiscount = ls.WithADiscount,
                            Repayment = ls.Repayment,
                        };
                        advancePayment.RestValue = advancePayment.AllValue - (empSalary - empSalary2);
                        advancePayment.InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - (empSalary - empSalary2)) ? (advancePayment.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayment.AllValue - (empSalary - empSalary2)) : advancePayment.InstallmentValue;
                        advancePaymentDetailsGrid.Add(row);
                    }
                }

                else
                {
                    model.AdvancePaymentGrid = UnitOfWork.AdvancePayments.GetAdvancePaymentByEmployeeId(0).ToGrid();
                    model.AdvancePaymentDetailsGrid = model.AdvancePaymentDetailsGrid;
                }
                var salaryEmp1 = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayment.DeductionDate).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId);
                var AdvanceRepayment1 = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayment.AdvancePaymentId);
                var empSalary1 = salaryEmp1.Select(s => s.Value).Sum() + AdvanceRepayment1.Select(s => s.PaymentValue).Sum();
                //****************************************
                var MonthDateOpenedSalary1 = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                var empSalary02 = salaryEmp1.Where(s => s.MonthDate == MonthDateOpenedSalary1).Select(s => s.Value).Sum();
                //****************************************

                model.AdvancePaymentId = advancePayment.AdvancePaymentId;
                model.EmployeeId = advancePayment.EmployeeId;
                model.Value = advancePayment.RestValue + repayment;
                model.InstallmentValue = advancePayment.InstallmentValue;
                model.DeductionDate = advancePayment.DeductionDate.FormatToString();
                model.IsInside = advancePayment.IsInside;
                model.AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums();
                model.CanCreate = ApplicationUser.Permissions.AdvancePayment_Create;
                model.CanEdit = ApplicationUser.Permissions.AdvancePayment_Edit;
                model.CanDelete = ApplicationUser.Permissions.AdvancePayment_Delete;
                model.AdvancePaymentDetailsGrid = advancePaymentDetailsGrid;//UnitOfWork.AdvancePayments.GetAdvancePaymentByEmployeeId(0).ToGrid(),
                model.EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid();
                model.AdvanseNameID = advancePayment.PremiumId;
                model.AdvancePaymentId = advancePayment.AdvancePaymentId;
                model.EmployeeId = advancePayment.EmployeeId;
                model.Value = advancePayment.AllValue - (empSalary1 - empSalary02) + repayment;
                model.InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - (empSalary1 - empSalary02)) ? (advancePayment.AllValue - (empSalary1 - empSalary02)) <= 0 ? 0 : (advancePayment.AllValue - (empSalary1 - empSalary02)) : advancePayment.InstallmentValue;//advancePayment.InstallmentValue,
                model.DeductionDate = advancePayment.DeductionDate.FormatToString();
                model.EmployeeName = advancePayment.Employee.GetFullName();
                model.PaymentValue = advancePaymentDetails.PaymentValue;
                model.PaymentDate = advancePaymentDetails.PaymentDate.FormatToString();
                model.PaymentType = advancePaymentDetails.PaymentType;
                model.WithADiscount = advancePaymentDetails.WithADiscount;
                model.BankBranchId = advancePaymentDetails.BankBranchId;
                model.BondNumber = advancePaymentDetails.BondNumber;
            }
            else
            {

            }
            return true;
        }

        public void Refresh(AdvancePaymentModel model)
        {
            if (model.CreateRefresh != true)
            {
                var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);
                if (employee == null)
                    return;
                model.AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums();
                model.Jobnumber = employee.JobInfo?.JobNumber.ToString();
                model.EmployeeName = employee.GetFullName();
                model.BankList = UnitOfWork.Banks.GetAll().ToList();
                model.BankBranchList = model.BankId > 0
                ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId ?? 0).ToList()
                : new HashSet<BankBranchListItem>();

                var advancePaymentGrid = new HashSet<AdvancePaymentGridRow>();
                var advancePayments = employee.AdvancePayments.Count() != 0 ? employee.AdvancePayments?.ToGrid() : null;
                if (advancePayments != null)
                {

                    foreach (var ls in advancePayments)
                    {

                        var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy((ls.DeductionDate.ToDateTime())).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
                        var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
                        var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                        //****************************************
                        var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                        var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                        //****************************************

                        var row = new AdvancePaymentGridRow()
                        {
                            EmployeeID = ls.EmployeeID,
                            AdvancePaymentId = ls.AdvancePaymentId,
                            DeductionDate = ls.DeductionDate,
                            EmployeeName = ls.EmployeeName,
                            PremiumName = employee.AdvancePayments?.Where(a => a.PremiumId == ls.PremiumId).FirstOrDefault().Premium.Name,
                            AllValue = ls.AllValue,
                            jobnumber = ls.jobnumber,
                            IsInside = ls.IsInside,
                            Value = ls.AllValue - (empSalary - empSalary2), //row.Value,
                            InstallmentValue = ls.InstallmentValue > (ls.AllValue - (empSalary - empSalary2)) ? (ls.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (ls.AllValue - (empSalary - empSalary2)) : ls.InstallmentValue,
                            Repayment = ls.Repayment,
                        };

                        advancePaymentGrid.Add(row);
                    }
                    model.AdvancePaymentGrid = advancePaymentGrid;
                }
                else
                {
                    model.AdvancePaymentGrid = UnitOfWork.AdvancePayments.GetAdvancePaymentByEmployeeId(0).ToGrid();

                }
                //********************************
                DateTime monthDate;
                var salaryLast = UnitOfWork.Salaries.GetLastSalary();
                monthDate = salaryLast?.MonthDate ?? Settings.Date;
                //********************************
                if (model.DeductionDate != null) model.SalaryMonthsListItem = CountFrozenMonths(model.DeductionDate.ToDateTime(), monthDate);

            }
            else
            {
                //********************************
                DateTime monthDate;
                var salaryLast = UnitOfWork.Salaries.GetLastSalary();
                monthDate = salaryLast?.MonthDate ?? Settings.Date;
                //********************************
                if (model.DeductionDate != null) model.SalaryMonthsListItem = CountFrozenMonths(model.DeductionDate.ToDateTime(), monthDate);
            }



        }
        public bool RefreshValue(AdvancePaymentModel model)
        {
            var advancePayment = UnitOfWork.AdvancePayments.Find(model.AdvancePaymentId);
            var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayment.DeductionDate).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId && a.IsFrozen == IsFrozen.IsNotFrozen);
            var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(model.AdvancePaymentId);
            var AdvanceRepayment2 = AdvanceRepayment.Where(s => s.AdvancePaymentDetailsId == model.AdvancePaymentDetailsId).Select(s => s.PaymentValue).Sum();
            var empSalary = advancePayment.AllValue - (salaryEmp.Select(s => s.Value).Sum() + (AdvanceRepayment.Select(s => s.PaymentValue).Sum() - AdvanceRepayment2));
            //****************************************
            var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
            var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
            //****************************************

            if (model.PaymentValue > (advancePayment.RestValue))
                return false;

            return true;
        }
        public virtual AdvancePaymentModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Edit))
                return Null<AdvancePaymentModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<AdvancePaymentModel>(RequestState.BadRequest);


            var advancePayment = UnitOfWork.AdvancePayments.GetAdvancePaymentById(id);
            var advancePaymentDetails = advancePayment.AdvancePaymentDetails.Where(a => a.Salary.IsClose == false).FirstOrDefault();
            //********************************
            DateTime monthDate;
            var salaryLast = UnitOfWork.Salaries.GetLastSalary();
            monthDate = salaryLast?.MonthDate ?? Settings.Date;
            //********************************
            return new AdvancePaymentModel()
            {
                AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums(),

                CanCreate = ApplicationUser.Permissions.AdvancePayment_Create,
                CanEdit = ApplicationUser.Permissions.AdvancePayment_Edit,
                CanDelete = ApplicationUser.Permissions.AdvancePayment_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                AdvanseNameID = advancePayment.PremiumId,
                AdvancePaymentId = advancePayment.AdvancePaymentId,
                EmployeeId = advancePayment.EmployeeId,
                Value = advancePayment.AllValue,
                InstallmentValue = advancePayment.InstallmentValue,
                DeductionDate = advancePayment.DeductionDate.FormatToString(),
                IsInside = advancePayment.IsInside,
                EmployeeName = advancePayment.Employee.GetFullName(),
                Date = advancePayment.Date.FormatToString(),
                MonthDate = advancePaymentDetails != null ? advancePaymentDetails?.MonthDate != null ? advancePaymentDetails.MonthDate.FormatToString() : advancePayment.DeductionDate.FormatToString() : advancePayment.DeductionDate.FormatToString(),
                SalaryMonthsListItem = CountFrozenMonths(advancePayment.DeductionDate, monthDate),
            };

        }
        public virtual AdvancePaymentModel FindRepayment(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.AdvancePayment_Edit))
                return Null<AdvancePaymentModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<AdvancePaymentModel>(RequestState.BadRequest);


            var advancePayment = UnitOfWork.AdvancePayments.GetAdvancePaymentById(id);
            var advancePaymentDetails = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(id); //advancePayment.AdvancePaymentDetails.Where(a=>a.Salary.IsClose==false).FirstOrDefault();
            var advancePaymentGrid = new HashSet<AdvancePaymentGridRow>();
            var advancePaymentDetailsGrid = new HashSet<AdvancePaymentDetailsGridRow>();
            if (advancePaymentDetails.Count() > 0)
            {
                foreach (var ls in advancePaymentDetails)
                {
                    var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayment.DeductionDate).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
                    var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
                    var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                    //****************************************
                    var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                    var empSalary02 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                    //****************************************

                    var row = new AdvancePaymentDetailsGridRow()
                    {
                        AdvancePaymentDetailstId = ls.AdvancePaymentDetailsId,
                        AdvancePaymentId = ls.AdvancePaymentId,
                        EmployeeID = advancePayment.EmployeeId,
                        DeductionDate = advancePayment.DeductionDate.FormatToString(),
                        EmployeeName = advancePayment.Employee.GetFullName(),
                        PremiumName = advancePayment.Premium.Name,
                        AllValue = advancePayment.AllValue,
                        Value = advancePayment.AllValue - (empSalary - empSalary02), //row.Value,
                        InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - empSalary) ? (advancePayment.AllValue - empSalary) <= 0 ? 0 : (advancePayment.AllValue - empSalary) : advancePayment.InstallmentValue,
                        MonthDate = ls.MonthDate.FormatToString(),
                        PaymentType = ls.PaymentType,
                        PaymentValue = ls.PaymentValue,
                        PaymentDate = ls.PaymentDate.FormatToString(),
                        WithADiscount = ls.WithADiscount,
                    };
                    advancePayment.RestValue = advancePayment.AllValue - (empSalary - empSalary02);
                    advancePayment.InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - (empSalary - empSalary02)) ? (advancePayment.AllValue - (empSalary - empSalary02)) <= 0 ? 0 : (advancePayment.AllValue - (empSalary - empSalary02)) : advancePayment.InstallmentValue;
                    advancePaymentDetailsGrid.Add(row);
                }
            }
            var salaryEmp1 = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayment.DeductionDate).Where(a => a.AdvancePaymentId == advancePayment.AdvancePaymentId);
            var AdvanceRepayment1 = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayment.AdvancePaymentId);
            var empSalary1 = salaryEmp1.Select(s => s.Value).Sum() + AdvanceRepayment1.Select(s => s.PaymentValue).Sum();
            //****************************************
            var MonthDateOpenedSalary1 = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
            var empSalary2 = salaryEmp1.Where(s => s.MonthDate == MonthDateOpenedSalary1).Select(s => s.Value).Sum();
            //****************************************

            return new AdvancePaymentModel()
            {
                AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums(),
                CanCreate = ApplicationUser.Permissions.AdvancePayment_Create,
                CanEdit = ApplicationUser.Permissions.AdvancePayment_Edit,
                CanDelete = ApplicationUser.Permissions.AdvancePayment_Delete,
                AdvancePaymentDetailsGrid = advancePaymentDetailsGrid,//UnitOfWork.AdvancePayments.GetAdvancePaymentByEmployeeId(0).ToGrid(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                AdvanseNameID = advancePayment.PremiumId,
                AdvancePaymentId = advancePayment.AdvancePaymentId,
                EmployeeId = advancePayment.EmployeeId,
                Value = advancePayment.AllValue - (empSalary1 - empSalary2),//advancePayment.AllValue,
                InstallmentValue = advancePayment.InstallmentValue > (advancePayment.AllValue - (empSalary1 - empSalary2)) ? (advancePayment.AllValue - (empSalary1 - empSalary2)) <= 0 ? 0 : (advancePayment.AllValue - (empSalary1 - empSalary2)) : advancePayment.InstallmentValue,//advancePayment.InstallmentValue,
                DeductionDate = advancePayment.DeductionDate.FormatToString(),
                EmployeeName = advancePayment.Employee.GetFullName(),
            };

        }
        public bool ViewInside(AdvanceDetectionReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetAll().Where(s => s.EmployeeId == model.Grid.FirstOrDefault().EmployeeId).ToList();//////////////////////

            if (salaries == null)
                return false;

            var grid = new HashSet<AdvanceDetectionReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new AdvanceDetectionReportGridRow()
                {
                    EmployeeName = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,////////
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,///////
                    //Date =,
                    Value = salary.Employee?.AdvancePayments.Where(a => a.IsInside).Sum(a => a.RestValue) ?? 0,
                    //Rest = ,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool ViewInside(EmployeeAdvanceDetectionReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByEmployeeIdAndDate(model.EmployeeId
                        , DateTime.Now, DateTime.Now).ToList();///////////////////////

            if (salaries == null)
                return false;

            var grid = new HashSet<EmployeeAdvanceDetectionReportGridRow>();

            foreach (var salary in salaries)
            {
                foreach (var advancePayments in salary.Employee.AdvancePayments.Where(a => a.IsInside))
                {
                    var row = new EmployeeAdvanceDetectionReportGridRow()
                    {
                        EmployeeId = salary.EmployeeId,
                        EmployeeName = salary.Employee?.GetFullName(),
                        JobNumber = salary.JobNumber, ///////
                        Value = advancePayments.RestValue,
                        InstallmentValue = advancePayments.InstallmentValue,
                        DeductionDate = advancePayments.DeductionDate.FormatToString(),
                        Rest = salary.Employee.AdvancePayments.Where(a => a.IsInside).Sum(a => a.RestValue)
                               - salaries.Sum(s => s.AdvancePremiumInside),
                        //Date =,
                    };

                    grid.Add(row);
                }
            }

            model.Grid = grid;

            return true;
        }
        public bool ViewOutside(AdvanceDetectionReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByDate(DateTime.Now, DateTime.Now);//////////////////////

            if (salaries == null)
                return false;

            var grid = new HashSet<AdvanceDetectionReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new AdvanceDetectionReportGridRow()
                {
                    EmployeeName = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,////////
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,///////
                    //Date =,
                    Value = salary.Employee?.AdvancePayments.Where(a => a.IsInside).Sum(a => a.RestValue) ?? 0,
                    //Rest = ,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool ViewOutside(EmployeeAdvanceDetectionReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByEmployeeIdAndDate(model.EmployeeId
                        , DateTime.Now, DateTime.Now).ToList();///////////////////////

            if (salaries == null)
                return false;

            var grid = new HashSet<EmployeeAdvanceDetectionReportGridRow>();

            foreach (var salary in salaries)
            {
                foreach (var advancePayments in salary.Employee.AdvancePayments.Where(a => a.IsInside == false))
                {
                    var row = new EmployeeAdvanceDetectionReportGridRow()
                    {
                        EmployeeId = salary.EmployeeId,
                        EmployeeName = salary.Employee?.GetFullName(),
                        JobNumber = salary.JobNumber, ///////
                        Value = advancePayments.RestValue,
                        InstallmentValue = advancePayments.InstallmentValue,
                        DeductionDate = advancePayments.DeductionDate.FormatToString(),
                        Rest = salary.Employee.AdvancePayments.Where(a => a.IsInside == false).Sum(a => a.RestValue)
                               - salaries.Sum(s => s.AdvancePremiumOutside),
                        //Date =
                    };

                    grid.Add(row);
                }
            }

            model.Grid = grid;

            return true;
        }
        public List<SalaryMonthsListItem> CountFrozenMonths(DateTime dateFrom, DateTime dateTo)
        {

            var FromDate = dateFrom;
            var ToDate = dateTo;

            List<DateTime> allDates = new List<DateTime>();
            var allDateList = new List<SalaryMonthsListItem>();

            for (DateTime date = dateFrom; date <= dateTo; date = date.AddDays(1))
                allDates.Add(date);
            foreach (var d in allDates.GroupBy(d => d.Month))
            {
                var row = new SalaryMonthsListItem()
                {
                    CountDays = DateTime.DaysInMonth(d.FirstOrDefault().Year, d.FirstOrDefault().Month),
                    Month = d.FirstOrDefault().Month,
                    Year = d.FirstOrDefault().Year,
                    MonthDate = d.FirstOrDefault().Year + "-" + d.FirstOrDefault().Month,
                    Date = d.FirstOrDefault().FormatToString(),
                };
                allDateList.Add(row);
            }

            return allDateList.ToList();
        }
        public int CountWithoutFrozenMonths(DateTime dateFrom, DateTime dateTo, List<SalaryMonthsListItem> salaryMonthsList)
        {

            var FromDate = dateFrom;
            var ToDate = dateTo;

            List<DateTime> allDates = new List<DateTime>();
            var allDateList = new List<SalaryMonthsListItem>();

            for (DateTime date = dateFrom; date <= dateTo; date = date.AddDays(1))
                allDates.Add(date);
            foreach (var d in allDates.GroupBy(d => d.Month))
            {
                if (!salaryMonthsList.Any(s => s.Date.ToDateTime().Date == d.FirstOrDefault().Date))//!!الشهور التي تم فيها تجميد السلف
                {

                    var row = new SalaryMonthsListItem()
                    {
                        CountDays = DateTime.DaysInMonth(d.FirstOrDefault().Year, d.FirstOrDefault().Month),
                        Month = d.FirstOrDefault().Month,
                        Year = d.FirstOrDefault().Year,
                        MonthDate = d.FirstOrDefault().Year + "-" + d.FirstOrDefault().Month,
                        Date = d.FirstOrDefault().FormatToString(),
                    };
                    allDateList.Add(row);
                }
            }

            return allDateList.Count();
        }

        private void Clear(AdvancePaymentModel model)
        {
            model.Value = 0;
            model.AdvancePaymentId = 0;
            model.DeductionDate = "";
            model.InstallmentValue = 0;
            model.IsInside = false;
        }
        private void Clear2(AdvancePaymentModel model)
        {
            model.PaymentValue = 0;
            model.AdvancePaymentDetailsId = 0;
            model.PaymentDate = "";
            model.BankBranchId = 0;
            model.BondNumber = "";
        }
    }
}