using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class SalaryRepository : Repository<Salary>, ISalaryRepository
    {
        private HrDbContext Context { get; }

        internal SalaryRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }
        public IEnumerable<Employee> GetEmployeeReport(EmployeeReportDto employeeReport)
        {
            var employees = Context.Employees
                .Include(e => e.Premiums)
                .Include(e => e.Booklet)
                .Include(e => e.Passport)
                .Include(e => e.ContactInfo)
                .Include(e => e.IdentificationCard)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.EmploymentValues)
                .Include(e => e.JobInfo)
                .Include(j => j.SalaryInfo)
                .ThenInclude(f => f.BankBranch)
                .ThenInclude(b => b.Bank)
                 .Include(e => e.JobInfo)
                .ThenInclude(j => j.Unit)
                .Include(e => e.JobInfo)
                .ThenInclude(u => u.Division)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Department)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Center)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.AdjectiveEmployee)
                .ThenInclude(a => a.AdjectiveEmployeeType)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnSearching)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnWork)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.Staffing)
                .ThenInclude(j => j.StaffingType)
                .Include(e => e.MilitaryData)
                .Include(e => e.Place)
                .ThenInclude(e => e.Branch)
                .Include(z => z.Evaluations)
                .Include(s => s.Salaries)
                .Include(s => s.AdvancePayments)
                .Where(s => s.IsActive == false)
                .AsQueryable();

            if (employeeReport.FirstName != null)
            {
                employees = employees.Where(e => e.FirstName == employeeReport.FirstName);
            }
            if (employeeReport.FatherName != null)
            {
                employees = employees.Where(e => e.FatherName == employeeReport.FatherName);
            }
            if (employeeReport.GrandfatherName != null)
            {
                employees = employees.Where(e => e.GrandfatherName == employeeReport.GrandfatherName);
            }
            if (employeeReport.LastName != null)
            {
                employees = employees.Where(e => e.LastName == employeeReport.LastName);
            }
            if (employeeReport.EnglishFirstName != null)
            {
                employees = employees.Where(e => e.EnglishFirstName == employeeReport.EnglishFirstName);
            }
            if (employeeReport.EnglishFatherName != null)
            {
                employees = employees.Where(e => e.EnglishFatherName == employeeReport.EnglishFatherName);
            }
            if (employeeReport.EnglishGrandfatherName != null)
            {
                employees = employees.Where(e => e.EnglishGrandfatherName == employeeReport.EnglishGrandfatherName);
            }
            if (employeeReport.EnglishLastName != null)
            {
                employees = employees.Where(e => e.EnglishLastName == employeeReport.EnglishLastName);
            }
            if (employeeReport.MotherName != null)
            {
                employees = employees.Where(e => e.MotherName == employeeReport.MotherName);
            }
            if (employeeReport.Gender != null)
            {
                employees = employees.Where(e => e.Gender == employeeReport.Gender);
            }
            if (employeeReport.BirthDateFrom != null && employeeReport.BirthDateTo != null)
            {
                employees = employees.Where(e => e.BirthDate >= employeeReport.BirthDateFrom && e.BirthDate <= employeeReport.BirthDateTo);
            }
            if (employeeReport.BirthPlace != null)
            {
                employees = employees.Where(e => e.BirthPlace == employeeReport.BirthPlace);
            }
            if (employeeReport.NationalNumber != null)
            {
                employees = employees.Where(e => e.NationalNumber == employeeReport.NationalNumber);
            }
            if (employeeReport.Religion >= 0)
            {
                employees = employees.Where(e => e.Religion == employeeReport.Religion);
            }
            if (employeeReport.NationalityId > 0)
            {
                employees = employees.Where(e => e.NationalityId == employeeReport.NationalityId);
            }
            if (employeeReport.BankID > 0)
            {
                employees = employees.Where(e => e.SalaryInfo.BankBranch.BankId == employeeReport.BankID);
            }
            if (employeeReport.BranchId > 0)
            {
                employees = employees.Where(e => e.SalaryInfo.BankBranch.BankBranchId == employeeReport.BranchId);
            }
            if (employeeReport.PlaceId > 0)
            {
                employees = employees.Where(e => e.PlaceId == employeeReport.PlaceId);
            }
            if (employeeReport.Address != null)
            {
                employees = employees.Where(e => e.Address == employeeReport.Address);
            }
            if (employeeReport.Phone != null)
            {
                employees = employees.Where(e => e.Phone == employeeReport.Phone);
            }
            if (employeeReport.Email != null)
            {
                employees = employees.Where(e => e.Email == employeeReport.Email);
            }
            if (employeeReport.SocialStatus != null)
            {
                employees = employees.Where(e => e.SocialStatus == employeeReport.SocialStatus);
            }
            if (employeeReport.ChildernCount > 0)
            {
                employees = employees.Where(e => e.ChildernCount == employeeReport.ChildernCount);
            }
            if (employeeReport.LibyanOrForeigner != null)
            {
                employees = employees.Where(e => e.LibyanOrForeigner == employeeReport.LibyanOrForeigner);
            }
            if (employeeReport.BloodType != null)
            {
                employees = employees.Where(e => e.BloodType == employeeReport.BloodType);
            }
            if (employeeReport.BookletNumber != null)
            {
                employees = employees.Where(e => e.Booklet.Number == employeeReport.BookletNumber);
            }
            if (employeeReport.BookletFamilyNumber != null)
            {
                employees = employees.Where(e => e.Booklet.FamilyNumber == employeeReport.BookletFamilyNumber);
            }
            if (employeeReport.BookletRegistrationNumber != null)
            {
                employees = employees.Where(e => e.Booklet.RegistrationNumber == employeeReport.BookletRegistrationNumber);
            }
            if (employeeReport.BookletIssueDate != null)
            {
                employees = employees.Where(e => e.Booklet.IssueDate == employeeReport.BookletIssueDate);
            }
            if (employeeReport.BookletIssuePlace != null)
            {
                employees = employees.Where(e => e.Booklet.IssuePlace == employeeReport.BookletIssuePlace);
            }
            if (employeeReport.BookletCivilRegistry != null)
            {
                employees = employees.Where(e => e.Booklet.CivilRegistry == employeeReport.BookletCivilRegistry);
            }
            if (employeeReport.PassportNumber != null)
            {
                employees = employees.Where(e => e.Passport.Number == employeeReport.PassportNumber);
            }
            if (employeeReport.PassportAutoNumber != null)
            {
                employees = employees.Where(e => e.Passport.AutoNumber == employeeReport.PassportAutoNumber);
            }
            if (employeeReport.PassportIssueDateFrom != null && employeeReport.PassportIssueDateTo != null)
            {
                employees = employees.Where(e => e.Passport.IssueDate >= employeeReport.PassportIssueDateFrom && e.Passport.IssueDate <= employeeReport.PassportIssueDateTo);
            }
            if (employeeReport.PassportIssuePlace != null)
            {
                employees = employees.Where(e => e.Passport.IssuePlace == employeeReport.PassportIssuePlace);
            }
            if (employeeReport.IdentificationCardNumber != null)
            {
                employees = employees.Where(e => e.IdentificationCard.Number == employeeReport.IdentificationCardNumber);
            }
            if (employeeReport.IdentificationCardIssueDateFrom != null && employeeReport.IdentificationCardIssueDateTo != null)
            {
                employees = employees.Where(e => e.IdentificationCard.IssueDate >= employeeReport.IdentificationCardIssueDateFrom
                              && e.IdentificationCard.IssueDate <= employeeReport.IdentificationCardIssueDateTo);
            }
            if (employeeReport.IdentificationCardIssuePlace != null)
            {
                employees = employees.Where(e => e.IdentificationCard.IssuePlace == employeeReport.IdentificationCardIssuePlace);
            }

            if (employeeReport.ContactInfoPhone != null)
            {
                employees = employees.Where(e => e.ContactInfo.Phone == employeeReport.ContactInfoPhone);
            }
            if (employeeReport.ContactInfoNote != null)
            {
                employees = employees.Where(e => e.ContactInfo.Note == employeeReport.ContactInfoNote);
            }
            if (employeeReport.ContactInfoNearKindr != null)
            {
                employees = employees.Where(e => e.ContactInfo.NearKindr == employeeReport.ContactInfoNearKindr);
            }
            if (employeeReport.ContactInfoRelativeRelation != null)
            {
                employees = employees.Where(e => e.ContactInfo.RelativeRelation == employeeReport.ContactInfoRelativeRelation);
            }
            if (employeeReport.ContactInfoNearPoint != null)
            {
                employees = employees.Where(e => e.ContactInfo.NearPoint == employeeReport.ContactInfoNearPoint);
            }
            if (employeeReport.ContactInfoAddress != null)
            {
                employees = employees.Where(e => e.ContactInfo.Address == employeeReport.ContactInfoAddress);
            }
            if (employeeReport.ContactInfoWorkAddress != null)
            {
                employees = employees.Where(e => e.ContactInfo.WorkAddress == employeeReport.ContactInfoWorkAddress);
            }
            if (employeeReport.DirectlyDateFrom != null && employeeReport.DirectlyDateTo != null)
            {
                employees = employees.Where(e => e.JobInfo.DirectlyDate >= employeeReport.DirectlyDateFrom && e.JobInfo.DirectlyDate <= employeeReport.DirectlyDateTo);
            }
            if (employeeReport.JobId > 0)
            {
                employees = employees.Where(e => e.JobInfo.JobId == employeeReport.JobId);
            }
            if (employeeReport.JobType > 0)
            {
                employees = employees.Where(e => e.JobInfo.JobType == employeeReport.JobType);
            }
            if (employeeReport.JobNumberInt != 0)
            {
                employees = employees.Where(e => e.JobInfo.JobNumber == employeeReport.JobNumberInt);
            }
            if (employeeReport.JobNumberApproved > 0)
            {
                employees = employees.Where(e => e.JobInfo.JobNumberApproved == employeeReport.JobNumberApproved);
            }
            if (employeeReport.CurrentSituationId > 0)
            {
                employees = employees.Where(e => e.JobInfo.CurrentSituationId == employeeReport.CurrentSituationId);
            }
            if (employeeReport.UnitId > 0)
            {
                employees = employees.Where(e => e.JobInfo.UnitId == employeeReport.UnitId);
            }
            if (employeeReport.DivisionId > 0)
            {
                employees = employees.Where(e => e.JobInfo.DivisionId == employeeReport.DivisionId);
            }
            if (employeeReport.DepartmentId > 0)
            {
                employees = employees.Where(e => e.JobInfo.DepartmentId == employeeReport.DepartmentId);
            }
            if (employeeReport.CenterId > 0)
            {
                employees = employees.Where(e => e.JobInfo.CenterId == employeeReport.CenterId);
            }
            if (employeeReport.DegreeNow > 0)
            {
                employees = employees.Where(e => e.JobInfo.DegreeNow == employeeReport.DegreeNow);
            }
            if (employeeReport.DateDegreeNowFrom != null && employeeReport.DateDegreeNowTo != null)
            {
                employees = employees.Where(e => e.JobInfo.DateDegreeNow >= employeeReport.DateDegreeNowFrom
                        && e.JobInfo.DateDegreeNow <= employeeReport.DateDegreeNowTo);
            }
            if (employeeReport.DateMeritDegreeNowFrom != null && employeeReport.DateMeritDegreeNowTo != null)
            {
                employees = employees.Where(e => e.JobInfo.DateMeritDegreeNow >= employeeReport.DateMeritDegreeNowFrom
                        && e.JobInfo.DateMeritDegreeNow <= employeeReport.DateMeritDegreeNowTo);
            }
            if (employeeReport.Bouns > 0)
            {
                employees = employees.Where(e => e.JobInfo.Bouns == employeeReport.Bouns);
            }
            if (employeeReport.DateBounsFrom != null && employeeReport.DateBounsTo != null)
            {
                employees = employees.Where(e => e.JobInfo.DateBouns >= employeeReport.DateBounsFrom
                        && e.JobInfo.DateBouns <= employeeReport.DateBounsTo);
            }
            if (employeeReport.DateMeritBouns != null)
            {
                employees = employees.Where(e => e.JobInfo.DateMeritBouns == employeeReport.DateMeritBouns);
            }
            if (employeeReport.AdjectiveEmployeeId > 0)
            {
                employees = employees.Where(e => e.JobInfo.AdjectiveEmployeeId == employeeReport.AdjectiveEmployeeId);
            }
            if (employeeReport.AdjectiveEmployeeTypeId > 0)
            {
                employees = employees.Where(e => e.JobInfo.AdjectiveEmployee.AdjectiveEmployeeTypeId == employeeReport.AdjectiveEmployeeTypeId);
            }
            if (employeeReport.StaffingId > 0)
            {
                employees = employees.Where(e => e.JobInfo.StaffingId == employeeReport.StaffingId);
            }
            if (employeeReport.StaffingTypeId > 0)
            {
                employees = employees.Where(e => e.JobInfo.Staffing.StaffingTypeId == employeeReport.StaffingTypeId);
            }
      
            if (employeeReport.ClassificationOnSearchingId > 0)
            {
                employees = employees.Where(e => e.JobInfo.ClassificationOnSearchingId == employeeReport.ClassificationOnSearchingId);
            }
            if (employeeReport.ClassificationOnWorkId > 0)
            {
                employees = employees.Where(e => e.JobInfo.ClassificationOnWorkId == employeeReport.ClassificationOnWorkId);
            }
            if (employeeReport.VacationBalance > 0)
            {
                employees = employees.Where(e => e.JobInfo.VacationBalance == employeeReport.VacationBalance);
            }
            if (employeeReport.JobInfoNotes != null)
            {
                employees = employees.Where(e => e.JobInfo.Notes == employeeReport.JobInfoNotes);
            }
            if (employeeReport.AdjectiveMilitary > 0)
            {
                employees = employees.Where(e => e.MilitaryData.AdjectiveMilitary == employeeReport.AdjectiveMilitary);
            }
            if (employeeReport.MilitaryNumber != null)
            {
                employees = employees.Where(e => e.MilitaryData.MilitaryNumber == employeeReport.MilitaryNumber);
            }
            if (employeeReport.Subunit != null)
            {
                employees = employees.Where(e => e.MilitaryData.Subunit == employeeReport.Subunit);
            }
            if (employeeReport.Rank != null)
            {
                employees = employees.Where(e => e.MilitaryData.Rank == employeeReport.Rank);
            }
            if (employeeReport.GranduationDateFrom != null && employeeReport.GranduationDateTo != null)
            {
                employees = employees.Where(e => e.MilitaryData.GranduationDate >= employeeReport.GranduationDateFrom
                   && e.MilitaryData.GranduationDate >= employeeReport.GranduationDateTo);
            }
            if (employeeReport.MotherUnit != null)
            {
                employees = employees.Where(e => e.MilitaryData.MotherUnit == employeeReport.MotherUnit);
            }
            if (employeeReport.College != null)
            {
                employees = employees.Where(e => e.MilitaryData.College == employeeReport.College);
            }

            return employees;
        }

        // // //
        public override Salary Find(object id)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                 .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                 .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                 .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards )
                .FirstOrDefault(s => s.SalaryId == (int)id);
        }

        public IEnumerable<HistorySubsended> GetHistorySubsended() => Context.HistorySubsended
          .Include(s => s.Salary)
    .Where(e => e.ISSubsended == true);
        public IEnumerable<SalaryPremium> GettAllSalaryPremmium() => Context.SalaryPremiums
                  .Include(e => e.Premium)
                  .Include(e => e.Salary)
                  .Where(s => s.PremiumId == 1);
        public IEnumerable<SalaryPremium> GetAllSalaryPremmium() => Context.SalaryPremiums
                .Include(e => e.Premium)
                .Include(e => e.Salary);

        public IEnumerable<Salary> GetClosedSalary() => Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.Employee)
                .ThenInclude(e => e.JobInfo)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium).Include(s => s.Employee)
                .ThenInclude(s => s.Vacations)
              .ThenInclude(e => e.VacationType)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)

                .Where(s => s.IsClose);

        public IEnumerable<Salary> GetClosedSalaryByMonth(int year, int month)
         => Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(s => s.AdvancePayments)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(e => e.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(s => s.Premium)
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(s => s.IsClose==false 
                && (s.MonthDate.Year == year && s.MonthDate.Month == month));

        public IEnumerable<Salary> GetOpenedSalary() => Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)   
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
            .ThenInclude(e => e.Premium)
            .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .ThenInclude(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                .ThenInclude(e => e.VacationType)
                .Include(p => p.SalaryInfo)
                .Include(s => s.AdvancePaymentDetails)
                .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards)
            .Include(s => s.Employee)
                .ThenInclude(e => e.JobInfo)
             .ThenInclude(e => e.EmploymentValues)
                        .Include(s => s.Employee)
                .ThenInclude(e => e.EndedServices)
            .Where(s => s.IsClose == false && s.Employee.IsDeleted  == false  && s.IsSubsendedSalary != true
                 && s.MonthDate == GetMonthDateOpenedSalary());

        public IEnumerable<Salary> GetOpenedSalarybyfin() => Context.Salaries
           .Include(p => p.Employee)
           .ThenInclude(p => p.SalaryInfo)
           .Include(s => s.Employee)
           .ThenInclude(e => e.AdvancePayments)
            .ThenInclude(e => e.Premium)
           .Include(s => s.AdvancePaymentDetails)
           .Include(s => s.Employee)
           .ThenInclude(e => e.Extraworks)
           .Include(s => s.Employee)
           .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
           .Include(s => s.Employee)
           .ThenInclude(e => e.Premiums)
           .ThenInclude(a => a.Premium)
           .Include(s => s.Employee)
           .ThenInclude(e => e.Salaries)
           .Include(p => p.Employee)
           .ThenInclude(p => p.WorkTimePaper)
           .Include(s => s.BankBranch)
           .ThenInclude(b => b.Bank)
           .Include(s => s.TemporaryPremiums)
           .Include(s => s.SalaryPremiums)
           .ThenInclude(s => s.Premium)
           .Include(s => s.Employee)
           .ThenInclude(e => e.JobInfo)
           .Include(s => s.Employee)
           .ThenInclude(e => e.Vacations)
           .ThenInclude(e => e.VacationType)
            .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards)
           .Where(s => s.IsClose == false && s.Employee.IsActive == true && s.tadawel > 0);

        public Salary GetOpenedSalaryByNationalNumber(string nationalNumber)
            => Context.Salaries
            .Include(s => s.SalaryInfo)
               .Include(p => p.Employee)
               .ThenInclude(p => p.SalaryInfo)
               .Include(s => s.Employee)
               .ThenInclude(e => e.AdvancePayments)
                .ThenInclude(e => e.Premium)
               .Include(s => s.AdvancePaymentDetails)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Extraworks)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Premiums)
               .ThenInclude(a => a.Premium)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Salaries)
               .Include(p => p.Employee)
               .ThenInclude(p => p.WorkTimePaper)
               .Include(s => s.BankBranch)
               .ThenInclude(b => b.Bank)
               .Include(s => s.TemporaryPremiums)
               .Include(s => s.SalaryPremiums)
               .ThenInclude(s => s.Premium)
               .Include(s => s.Employee)
               .ThenInclude(e => e.JobInfo)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Vacations)
               .ThenInclude(e => e.VacationType)
            .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards)
               .FirstOrDefault(s => s.IsClose == false && s.Employee.IsActive == true && s.Employee.SalaryInfo.FinancialNumber == nationalNumber);
        public Salary GetOpenedSalaryByNationalNumber2(string nationalNumber)
            => Context.Salaries
               .Include(p => p.Employee)
               .ThenInclude(p => p.SalaryInfo)
               .Include(s => s.Employee)
               .ThenInclude(e => e.AdvancePayments)
                .ThenInclude(e => e.Premium)
               .Include(s => s.AdvancePaymentDetails)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Extraworks)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Premiums)
               .ThenInclude(a => a.Premium)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Salaries)
               .Include(p => p.Employee)
               .ThenInclude(p => p.WorkTimePaper)
               .Include(s => s.BankBranch)
               .ThenInclude(b => b.Bank)
               .Include(s => s.TemporaryPremiums)
               .Include(s => s.SalaryPremiums)
               .ThenInclude(s => s.Premium)
               .Include(s => s.Employee)
               .ThenInclude(e => e.JobInfo)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Vacations)
               .ThenInclude(e => e.VacationType)
               .FirstOrDefault(s => s.IsClose == false && s.Employee.IsActive == true && s.IsImportExcel == false && s.IsSuspended == false);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public IEnumerable<Salary> GetSalaryByMonth(int year, int month)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .ThenInclude(e => e.Premium)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                   .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
               .ThenInclude(e => e.JobInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards)
                .Where(a => a.MonthDate.Year == year &&
                            a.MonthDate.Month == month &&
                            a.Employee.IsActive == true);
        }

        public IEnumerable<Salary> GetSalaryBySubsended(int year, int month)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .ThenInclude(e => e.Premium)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                   .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Where(a => a.MonthDate.Year == year &&
                            a.MonthDate.Month == month &&
                            a.Employee.IsActive == true && a.IsSuspended == true);
        }

        public IEnumerable<Salary> CheckExsistByMonth(int year, int month)
        {
            return Context.Salaries
                  .Include(p => p.Employee)
                  .Where(a => a.MonthDate.Year == year && a.MonthDate.Month == month);
        }

        public bool AdvancePremiumFreeze1() => Context.Salaries
               .Include(p => p.Employee)
               .ThenInclude(p => p.SalaryInfo)
                .Where(p => p.Employee.SalaryInfo.AdvancePremiumFreezeState).Any();
        public bool FinancialImport() => Context.Salaries
          .Include(p => p.Employee)
          .ThenInclude(p => p.SalaryInfo)
           .Where(p => p.Employee.SalaryInfo.FinancialImportState).Any();

        public IEnumerable<SalaryPremium> GetTemSalaryPremiumBy(long salaryId)
        {
            return Context.SalaryPremiums
                .Include(e => e.Premium)
                .Include(e => e.Salary)
                .Where(e => e.SalaryId == salaryId
                && e.IsAdvansePremmium == ISAdvancePremmium.ISNotAdvance
                && e.IsTemporary == IsTemporary.IsTemporary);
        }

        public override IEnumerable<Salary> GetAll()
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.AdvancePaymentDetails)
            .Include(p => p.SalaryInfo)
                       ;
        }
        //
        public IEnumerable<Salary> GetSalaryByEmployeeAndMonth(int year, int month, int salaryId)
        {
            return Context.Salaries
               .Include(p => p.Employee)
               .ThenInclude(p => p.SalaryInfo)
               .Include(s => s.Employee)
               .ThenInclude(e => e.AdvancePayments)
               .Include(s => s.AdvancePaymentDetails)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Extraworks)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Absences)
                     .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
               .Include(s => s.Employee)
               .ThenInclude(e => e.Salaries)
               .Include(s => s.BankBranch)
               .ThenInclude(b => b.Bank)
               .Include(s => s.TemporaryPremiums)
               .Include(s => s.SalaryPremiums)
               .ThenInclude(s => s.Premium)
               .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
               .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(p => p.Employee)
                .ThenInclude(p => p.Rewards)
               .Where(a => a.MonthDate.Year == year && a.MonthDate.Month == month && a.SalaryId == salaryId && a.Employee.IsActive == true);
        }

        public IEnumerable<Salary> GetSalaryByEmployeeIdAndDate(int employeeId, DateTime dateFrom, DateTime dateTo)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                    && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1)
                    && a.EmployeeId == employeeId);//&& (a.AdvancePremiumInside > 0 || a.AdvancePremiumOutside > 0 && a.Employee.IsActive == false));
        }

        public IEnumerable<Salary> GetSalaryByDate(DateTime dateFrom, DateTime dateTo)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                    && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1));// (a.AdvancePremiumInside > 0 || a.AdvancePremiumOutside > 0 && a.Employee.IsActive == false));
        }
        public IEnumerable<Salary> GetSalaryByDateEndJob(DateTime dateFrom, DateTime dateTo)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo )
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                    && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1)
                         && (a.IsClose == true));
        }
        public IEnumerable<Salary> GetSalaryAdvanceByEmployeeId(int employeeId)
        {
            return Context.Salaries
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Where(s => s.EmployeeId == employeeId);
        }

        public IEnumerable<Salary> GetSalaryByEmployeeID(int employeeId)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(e => e.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(s => s.EmployeeId == employeeId);
        }
        public IEnumerable<Salary> GetSalaryBy(DateTime date, int month)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)

                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType);
        }
        public Salary GetSalaryBy(int employeeId, DateTime date)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(p => p.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences) 
                .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
         
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .FirstOrDefault(a => a.MonthDate == new DateTime(date.Year, date.Month, 1)
                            && a.EmployeeId == employeeId);
        }

        public IEnumerable<Salary> GetSalaryBy(int employeeId, DateTime dateFrom, DateTime dateTo)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                            && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1)
                            && a.EmployeeId == employeeId && a.Employee.IsActive == false);

        }
        
        public Salary GetLastSalary() => Context.Salaries
       .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.JobInfo)
            .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
            .Include(s => s.AdvancePaymentDetails)
            .OrderByDescending(s => s.MonthDate)
            .FirstOrDefault();
        public Salary GetLastSalaryByEmpId(int id) => Context.Salaries
    .Include(p => p.Employee)
             .ThenInclude(p => p.SalaryInfo)
             .Include(s => s.Employee)
             .ThenInclude(e => e.AdvancePayments)
             .Include(s => s.Employee)
             .ThenInclude(e => e.Extraworks)
             .Include(s => s.Employee)
             .ThenInclude(e => e.Absences)
               .Include(s => s.Employee)
             .ThenInclude(e => e.Sanctions)
             .Include(s => s.Employee)
             .ThenInclude(e => e.Premiums)
             .ThenInclude(a => a.Premium)
             .Include(s => s.Employee)
             .ThenInclude(e => e.Salaries)
             .Include(s => s.BankBranch)
             .ThenInclude(b => b.Bank)
             .Include(s => s.TemporaryPremiums)
             .Include(s => s.SalaryPremiums)
             .ThenInclude(s => s.Premium)
             .Include(s => s.Employee)
             .ThenInclude(e => e.JobInfo)
         .Include(p => p.Employee)
             .ThenInclude(p => p.WorkTimePaper)
         .Include(s => s.Employee)
             .ThenInclude(e => e.Vacations)
               .ThenInclude(e => e.VacationType)
         .Include(s => s.AdvancePaymentDetails)
         .OrderByDescending(s => s.MonthDate).Where(e=> e.EmployeeId==id)
         .FirstOrDefault();
        public Salary GetLastClosedSalary() => Context.Salaries
            .OrderByDescending(s => s.MonthDate)
            .FirstOrDefault(s => s.IsClose);

        public IEnumerable<TemporaryPremium> GetTemporaryPremium(long salaryId)
        {
            return Context.TemporaryPremiums
                .Where(t => t.SalaryId == salaryId);
        }

        public void RemoveTemporaryPremium(TemporaryPremium temporaryPremium) => Context.Remove(temporaryPremium);
        public void RemoveSalaryPremium(IEnumerable<SalaryPremium> salaryPremiums) => Context.RemoveRange(salaryPremiums);

        public TemporaryPremium FindTemporaryPremium(int temporaryPremiumId)
            => Context.TemporaryPremiums
                .Include(p => p.Salary)
                .FirstOrDefault(a => a.TemporaryPremiumId == temporaryPremiumId);


        public IEnumerable<EmployeePremium> GetNotTemEmployeePremiumBy(int employeeId)
        {
            var pr = Context.EmployeePremiums
            .Include(e => e.Premium)
            .Include(e => e.Employee)
            .Where(e => e.EmployeeId == employeeId /*&&e.Premium.ISAdvancePremmium==ISAdvancePremmium.ISNotAdvance &&e.IsTemporary==IsTemporary.IsNotTemporary*/ ).OrderBy(a => a.PremiumId);
            return pr;
        }

        //public IEnumerable<SalaryPremium> FindSalaryPremium(int premiumId, long salaryId)
        //    => Context.SalaryPremiums
        //        .Include(s => s.Premium)
        //        .Include(s => s.Premium)
        //        .Where(s => s.PremiumId == premiumId && s.SalaryId == salaryId);

        public bool TemporaryPremiumIsExisted(int temporaryPremiumId, long salaryId)
        {
            throw new NotImplementedException();
        }

        public bool TemporaryPremiumIsExisted(int temporaryPremiumId, long salaryId, int idToExcept)
        {
            throw new NotImplementedException();
        }



        public int SuspendedSalaryCount()
            => Context.Salaries
                .Count(s => !s.IsClose && s.IsSuspended);

        public IEnumerable<Salary> GetSerchSalaryAdvPayement(int BankId, int BankBranshId, int Year, int Month) => Context.Salaries

              .Include(p => p.Employee)
              .ThenInclude(p => p.SalaryInfo)
              .Include(s => s.Employee)
              .ThenInclude(e => e.AdvancePayments)
              .Include(s => s.AdvancePaymentDetails)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Extraworks)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Premiums)
              .ThenInclude(a => a.Premium)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Salaries)
              .Include(s => s.BankBranch)
              .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
              .Include(s => s.TemporaryPremiums)
              .Include(s => s.SalaryPremiums)
              .ThenInclude(s => s.Premium)
              .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Job)
          .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department )
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center )
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)

              .Where(s => s.IsClose == true && s.Employee.IsActive == false && s.BankBranch.BankId == BankId && s.MonthDate.Year == Year && (s.AdvancePremiumInside >= 1 || s.AdvancePremiumOutside >= 1) && s.MonthDate.Month == Month && (s.AdvancePremiumInside >= 1 || s.AdvancePremiumOutside >= 1) && s.BankBranch.BankBranchId == BankBranshId || (s.IsClose == true && s.BankBranch.BankId == BankId && (s.AdvancePremiumInside >= 1 || s.AdvancePremiumOutside >= 1) && BankBranshId == 0 && s.MonthDate.Year == Year && s.MonthDate.Month == Month));

        //public IEnumerable<SalaryPremium> GetSalaryPremium(int year, int month)
        //{
        //    return Context.SalaryPremiums
        //        .Include(e => e.Premium)
        //        .Include(e => e.advancePayment)
        //        .Include(e => e.Salary)
        //        .Where(m => m.MonthDate.Month == month && m.MonthDate.Year == year)

        //      ;
        //}

        public IEnumerable<AdvancePayment> GetSalaryAdvanceBy(int employeeId) => Context.AdvancePayments
          .Include(e => e.Premium)
          .Include(e => e.Employee)
          .Include(s => s.AdvancePaymentDetails)
          .Where(e => e.EmployeeId == employeeId && e.Premium.ISAdvancePremmium == ISAdvancePremmium.ISAdvance).OrderBy(a => a.PremiumId);
        public IEnumerable<AdvancePaymentDetails> GetSalaryAdvanceDetailsBy(DateTime deductionDate) => Context.AdvancePaymentDetails
         .Include(e => e.Salary)
         .ThenInclude(e => e.Employee)
            .Include(e => e.AdvancePayment)
         .Where(s => s.MonthDate >= (new DateTime(deductionDate.Year, deductionDate.Month, 1)));

        public IEnumerable<SalaryPremium> GetSalaryPremiumBy(long salaryId) => Context.SalaryPremiums
          .Include(e => e.Premium)
            .Include(e => e.Salary)
            .Where(e => e.SalaryId == salaryId && e.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && e.Premium.IsTemporary == IsTemporary.IsTemporary).OrderBy(a => a.PremiumId);


        public IEnumerable<Salary> GetSerchSalarySummary(int Year, int Month) => Context.Salaries

                 .Include(p => p.Employee)
                 .ThenInclude(p => p.SalaryInfo)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.AdvancePayments)
                 .Include(s => s.AdvancePaymentDetails)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.Extraworks)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.Salaries)
                 .Include(s => s.BankBranch)
                 .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                 .Include(s => s.TemporaryPremiums)
                 .Include(s => s.SalaryPremiums)
                 .ThenInclude(s => s.Premium)
                 .Include(s => s.Employee)
                 .ThenInclude(e => e.JobInfo)
                  .ThenInclude(e => e.Job)
                .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center)
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)

                    .Where(s => s.IsClose == true && s.Employee.IsActive == false && s.MonthDate.Year == Year && s.MonthDate.Month == Month || (s.IsClose == true && s.MonthDate.Year == Year && s.MonthDate.Month == Month));



        /// /// /// /// /// //// //

        public IEnumerable<Salary> GetSerchSalaryDifrancess(int BankId, int BankBranshId, int Year, int Month) => Context.Salaries

            .Include(p => p.Employee)
            .ThenInclude(p => p.SalaryInfo)
            .Include(s => s.Employee)
            .ThenInclude(e => e.AdvancePayments)
            .Include(s => s.AdvancePaymentDetails)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Extraworks)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Premiums)
            .ThenInclude(a => a.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Salaries)
            .Include(s => s.BankBranch)
            .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
            .Include(s => s.TemporaryPremiums)
            .Include(s => s.SalaryPremiums)
            .ThenInclude(s => s.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.JobInfo)
             .ThenInclude(e => e.Job)
           .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center)
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)

            .Where(s => s.IsClose == true && s.BankBranch.BankId == BankId && s.MonthDate.Year == Year && s.MonthDate.Month == Month && s.BankBranch.BankBranchId == BankBranshId && s.DifrancessSetting >= 1 || (s.IsClose == true && s.BankBranch.BankId == BankId && BankBranshId == 0 && s.MonthDate.Year == Year && s.MonthDate.Month == Month && s.DifrancessSetting >= 1));
        public IEnumerable<SalaryPremium> GetTemSalaryPremium()
        {
            return Context.SalaryPremiums
                .Include(e => e.Premium)
                .Include(e => e.Salary)
                .Where(e => e.IsAdvansePremmium == ISAdvancePremmium.ISNotAdvance
                && e.IsTemporary == IsTemporary.IsTemporary);
        }
        public IEnumerable<Salary> GetSerchSalary(int BankId, int BankBranshId, int Year, int Month) => Context.Salaries

              .Include(p => p.Employee)
              .ThenInclude(p => p.SalaryInfo)
              .Include(s => s.Employee)
              .ThenInclude(e => e.AdvancePayments)
              .Include(s => s.AdvancePaymentDetails)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Extraworks)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Premiums)
              .ThenInclude(a => a.Premium)
              .Include(s => s.Employee)
              .ThenInclude(e => e.Salaries)
              .Include(s => s.BankBranch)
              .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
              .Include(s => s.TemporaryPremiums)
              .Include(s => s.SalaryPremiums)
              .ThenInclude(s => s.Premium)
              .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Job)
             .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center)
            .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)

              .Where(s => s.IsClose == true && s.BankBranch.BankId == BankId && s.Employee.IsActive == false && s.MonthDate.Year == Year && s.MonthDate.Month == Month && s.BankBranch.BankBranchId == BankBranshId || (s.IsClose == true && s.BankBranch.BankId == BankId && BankBranshId == 0 && s.MonthDate.Year == Year && s.MonthDate.Month == Month));

        public IEnumerable<AdvancePayment> GetEmployeeAdvance() => Context.AdvancePayments
         .Include(e => e.Premium)
         .Include(e => e.Employee)
         .ThenInclude(s => s.Premiums)
         .Include(e => e.Employee)
         .ThenInclude(s => s.AdvancePayments)
         .Include(s => s.AdvancePaymentDetails);
        //public IEnumerable<AdvancePayment> GetSalaryAdvanceBy(int employeeId) => Context.AdvancePayments
        //  .Include(e => e.Premium)
        //  .Include(e => e.Employee)
        //  .Where(e => e.EmployeeId == employeeId && e.Premium.ISAdvancePremmium == ISAdvancePremmium.ISAdvance).OrderBy(a => a.PremiumId);


        public IEnumerable<Employee> GetEmployeeReportDate(EmployeeReportDto employeeReport)
        {

            var employees = Context.Employees
                .Include(e => e.Premiums)
                .Include(e => e.Booklet)
                .Include(e => e.Passport)
                .Include(e => e.ContactInfo)
                .Include(e => e.IdentificationCard)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.EmploymentValues)
                .Include(e => e.JobInfo)
                .Include(j => j.SalaryInfo)
                .ThenInclude(f => f.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.Unit)
                .Include(e => e.JobInfo)
                .ThenInclude(u => u.Division)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Department)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Center)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.AdjectiveEmployee)
                .ThenInclude(a => a.AdjectiveEmployeeType)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnSearching)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnWork)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.Staffing)
                .ThenInclude(j => j.StaffingType)
                .Include(e => e.MilitaryData)
                .Include(e => e.Place)
                .ThenInclude(e => e.Branch)
                .Include(z => z.Evaluations)
                .Include(s => s.Salaries)
                 .Include(s => s.Sanctions)
                .Include(s => s.AdvancePayments)
                .ThenInclude(s => s.AdvancePaymentDetails)
                .Include(p => p.WorkTimePaper)
                .Include(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.IsActive == true)
                .AsQueryable();

            if (employeeReport.BankID > 0)
            {
                employees = employees.Where(s => s.SalaryInfo.BankBranch.BankId == employeeReport.BankID);
            }
            if (employeeReport.BranchId > 0)
            {
                employees = employees.Where(e => e.SalaryInfo.BankBranch.BankBranchId == employeeReport.BranchId);
            }
            if (employeeReport.JobNumberInt != 0)
            {
                employees = employees.Where(e => e.EmployeeId == employeeReport.JobNumberInt);
            }

            if (employeeReport.UnitId > 0)
            {
                employees = employees.Where(e => e.JobInfo.UnitId == employeeReport.UnitId);
            }
            if (employeeReport.DivisionId > 0)
            {
                employees = employees.Where(e => e.JobInfo.DivisionId == employeeReport.DivisionId);
            }
            if (employeeReport.DepartmentId > 0)
            {
                employees = employees.Where(e => e.JobInfo.DepartmentId == employeeReport.DepartmentId);
            }


            if (employeeReport.CenterId > 0)
            {
                employees = employees.Where(e => e.JobInfo.CenterId == employeeReport.CenterId);
            }




            return employees;




        }
        public IEnumerable<Employee> GetEmployeeReportDate()
        {

            var employees = Context.Employees
                .Include(e => e.Premiums)
                .Include(e => e.Booklet)
                .Include(e => e.Passport)
                .Include(e => e.ContactInfo)
                .Include(e => e.IdentificationCard)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.EmploymentValues)
                .Include(e => e.JobInfo)
                .Include(j => j.SalaryInfo)
                .ThenInclude(f => f.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.Unit)
                .Include(e => e.JobInfo)
                .ThenInclude(u => u.Division)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Department)
                .Include(e => e.JobInfo)
                .ThenInclude(d => d.Center)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.AdjectiveEmployee)
                .ThenInclude(a => a.AdjectiveEmployeeType)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnSearching)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.ClassificationOnWork)
                .Include(e => e.JobInfo)
                .ThenInclude(j => j.Staffing)
                .ThenInclude(j => j.StaffingType)
                .Include(e => e.MilitaryData)
                .Include(e => e.Place)
                .ThenInclude(e => e.Branch)
                .Include(z => z.Evaluations)
                .Include(s => s.Salaries)
                 .Include(s => s.Sanctions)
                .Include(s => s.AdvancePayments)
                .ThenInclude(s => s.AdvancePaymentDetails)
                .Include(p => p.WorkTimePaper)
                .Include(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                .Where(a => a.IsActive == true)
                .AsQueryable();

            return employees;
        }

        public IEnumerable<Salary> GetClipboardBanking(int BankId, int BankBranshId, int Year, int Month)
        {

            var salary = Context.Salaries
            .Include(p => p.Employee)
            .ThenInclude(p => p.SalaryInfo)
            .Include(s => s.Employee)
            .ThenInclude(e => e.AdvancePayments)
            .Include(s => s.AdvancePaymentDetails)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Extraworks)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Premiums)
            .ThenInclude(a => a.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Salaries)
            .Include(s => s.BankBranch)
            .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
            .ThenInclude(p => p.WorkTimePaper)
            .Include(s => s.TemporaryPremiums)
            .Include(s => s.SalaryPremiums)
            .ThenInclude(s => s.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.JobInfo)
            .ThenInclude(e => e.Job)
           .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Vacations)
            .ThenInclude(e => e.VacationType)

            .Where(s => s.MonthDate.Year == Year && s.MonthDate.Month == Month);
            if (BankId > 0)
            {
                salary = salary.Where(s => s.BankBranch.BankId == BankId);
            }
            if (BankBranshId > 0)
            {
                salary = salary.Where(e => e.BankBranchId == BankBranshId);
            }
            return salary;
        }


        public IEnumerable<Salary> GetEndServiceSalaryByEmployeeID(int employeeId, DateTime dateFrom, DateTime dateTo)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                  .ThenInclude(e => e.VacationType)
                 .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                            && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1)
                            && a.EmployeeId == employeeId );
        }
         public IEnumerable<Salary> GetCertificateOfLastPayment(int employeeId)
        {
            return Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(p => p.Employee)
                .ThenInclude(p => p.JobInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Salaries)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Vacations)
                .ThenInclude(e => e.VacationType)
                .Include(s => s.Employee)
                .ThenInclude (d=> d.EndedServices)
                     .Where(a => a.EmployeeId == employeeId);
        }

      
        public IEnumerable<Salary> GetAlimony(int courtId, int Year, int Month)
        {

            var salary = Context.Salaries
             .Include(p => p.SalaryInfo)
            .ThenInclude(p => p.Court)
            .Include(p => p.Employee)
            .ThenInclude(p => p.SalaryInfo)
            .ThenInclude(p => p.Court)
            .Include(s => s.Employee)
            .ThenInclude(e => e.AdvancePayments)
            .Include(s => s.AdvancePaymentDetails)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Extraworks)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Absences)
                  .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Premiums)
            .ThenInclude(a => a.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Salaries)
            .Include(s => s.BankBranch)
            .ThenInclude(b => b.Bank)
            .Include(p => p.Employee)
            .ThenInclude(p => p.WorkTimePaper)
            .Include(s => s.TemporaryPremiums)
            .Include(s => s.SalaryPremiums)
            .ThenInclude(s => s.Premium)
            .Include(s => s.Employee)
            .ThenInclude(e => e.JobInfo)
            .ThenInclude(e => e.Job)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Unit)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Division)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Department)
            .Include(s => s.Employee)
              .ThenInclude(e => e.JobInfo)
               .ThenInclude(e => e.Center)
            .Include(s => s.Employee)
            .ThenInclude(e => e.Vacations)
            .ThenInclude(e => e.VacationType)

            .Where(s => s.MonthDate.Year == Year && s.MonthDate.Month == Month && s.AlimonyValue > 0);
            if (courtId > 0)
            {
                salary = salary.Where(s => s.Employee.SalaryInfo.Court.CourtId == courtId);
            }

            return salary;
        }
        public bool AdvanceDetailsFreeze(int advancePaymentDetailsId) => Context.AdvancePaymentDetails
       .Include(e => e.Salary)
       .ThenInclude(e => e.Employee)
          .Include(e => e.AdvancePayment)
               .Where(p => p.AdvancePaymentDetailsId == advancePaymentDetailsId && p.IsFrozen == IsFrozen.IsNotFrozen).Any();
        public IEnumerable<Salary> GetSalary(EmployeeReportDto employeeReport)
        {
            var salaries = Context.Salaries
                .Include(p => p.Employee)
                .ThenInclude(p => p.SalaryInfo)
                .Include(s => s.Employee)
                .ThenInclude(e => e.AdvancePayments)
                .Include(s => s.AdvancePaymentDetails)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Extraworks)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Absences)
                      .Include(s => s.Employee)
                .ThenInclude(e => e.Sanctions)
                .Include(s => s.Employee)
                .ThenInclude(e => e.Premiums)
                .ThenInclude(a => a.Premium)
                .Include(s => s.BankBranch)
                .ThenInclude(b => b.Bank)
                .Include(s => s.TemporaryPremiums)
                .Include(s => s.SalaryPremiums)
                .ThenInclude(s => s.Premium)
                .Include(p => p.Employee)
                .ThenInclude(p => p.WorkTimePaper).AsQueryable();

            if (employeeReport.BankID > 0)
            {
                salaries = salaries.Where(s => s.SalaryInfo.BankBranch.BankId == employeeReport.BankID);
            }
            if (employeeReport.BranchId > 0)
            {
                salaries = salaries.Where(e => e.SalaryInfo.BankBranch.BankBranchId == employeeReport.BranchId);
            }
            if (employeeReport.JobNumberInt != 0)
            {
                salaries = salaries.Where(e => e.EmployeeId == employeeReport.JobNumberInt);
            }


            if (employeeReport.Month > 0)
            {
                salaries = salaries.Where(e => e.MonthDate.Month == employeeReport.Month);
            }
            if (employeeReport.Year > 0)
            {
                salaries = salaries.Where(e => e.MonthDate.Year == employeeReport.Year);
            }
            return salaries;
        }
        public IEnumerable<Employee> GetAllEmployee()
        {
            return Context.Employees
                .Include(e => e.JobInfo)
                .Include(e => e.SalaryInfo)
                .Where(e => e.IsDeleted == false);
        }
        public DateTime GetMonthDateOpenedSalary() => Context.Salaries
          .Where(s => s.IsClose == false && s.Employee.IsActive == true && s.IsSubsendedSalary != true)
          .OrderByDescending(s => s.MonthDate)
          .FirstOrDefault().MonthDate;
    }


}