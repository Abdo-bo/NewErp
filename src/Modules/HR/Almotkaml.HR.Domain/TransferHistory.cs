using Almotkaml.HR.Domain.TransferFactory;
using System;

namespace Almotkaml.HR.Domain
{
    public class TransferHistory
    {
        internal TransferHistory()
        {

        }
        public static TransferHistory New(int employeeId, DateTime date, int centerId,  int departmentId, int divisionId, int unitId,int positionId)
        {
            Check.NotNull(employeeId, nameof(employeeId));
      //      Check.NotNull(departmentId, nameof(departmentId));
      //      Check.NotNull(divisionId, nameof(divisionId));
      //   //   Check.NotNull(unitId, nameof(unitId));
      //      Check.NotNull(centerId, nameof(centerId));
      ////      Check.NotNull(positionId, nameof(positionId));

            var transferHistory = new TransferHistory()
            {
                EmployeeId = employeeId,
                DepartmentId = departmentId,
                DivisionId = divisionId,
                UnitId = unitId,
                CenterId = centerId,
                PositionId = positionId,
                 Date = date
            };


            return transferHistory;
        }
        public static TransferHistory New(int employeeId, DateTime date, Department department, Division division, Unit unit, Center center, Position position)
        {
            Check.NotNull(employeeId, nameof(employeeId));
            //Check.NotNull(department, nameof(department));
            //Check.NotNull(division, nameof(division));
            //Check.NotNull(unit, nameof(unit));
            //Check.NotNull(center, nameof(center));
            //Check.NotNull(position, nameof(position));

            var transferHistory = new TransferHistory()
            {
                EmployeeId = employeeId,
                Department = department,
                Division = division,
                Unit = unit,
                Position = position,
                Center = center,
                Date= date
            };

            return transferHistory;
        }
        internal TransferHistory(Employee employee)
        {
            Employee = employee;
        }

        public int TransferHistoryId { get; internal set; }
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; set; }
        public int? DepartmentId { get; private set; }
        public Department Department { get; private set; }
        public int? DivisionId { get; private set; }
        public Division Division { get; private set; }
        public int? UnitId { get; private set; }
        public Unit Unit { get; private set; }
        public DateTime Date { get; internal set; }
        public int? CenterId { get; private set; }
        public Center Center { get; private set; }
        public int? PositionId { get; private set; }
        public Position Position { get; private set; }

        public void Modify(int employeeId, DateTime date,  int centerId,int departmentId, int divisionId, int unitId, int positionId)
        {
            Check.NotNull(EmployeeId, nameof(employeeId));

            EmployeeId = employeeId;
            DepartmentId = departmentId;
            DivisionId = divisionId;
            UnitId = unitId;
            CenterId = centerId;
            PositionId = positionId;
            Date = date;
        }
        public void Modify(int employeeId, DateTime date, Department department, Division division, Unit unit, Center center, Position position)
        {
            Check.NotNull(employeeId, nameof(employeeId));
        
            EmployeeId = employeeId;
            Department = department;
            Division = division;
            Unit = unit;
            Position = position;
            Center = center;
            Date = date;
        }

    }
}
