using System;

namespace Almotkaml.HR.Domain.EndServicesFactory
{
    public interface IEmployeeId
    {
        ICauseOfEndService WithEmployeeId(int employeeid);
        ICauseOfEndService WithEmployee(Employee employee);
    }
    public interface ICauseOfEndService
    {
        ICause WithCauseOfEndService(CauseOfEndService causeOfEndService);
    }
    public interface ICause
    {
        IDate WithCause(string cause);
    }
    public interface IDate
    {
        IDecisionNumber WithDate(DateTime decisionDate);

    }
    public interface IDecisionNumber
    {
        ITransferredTo WithDecisionNumber(string decisionNumber);

    }
    public interface ITransferredTo
    {
        IOldSituationId WithTransferredTo(string transferredTo);

    }
    public interface IOldSituationId
    {
        IDeathDate WithOldSituationId(int oldSituationId);

    }
    public interface IDeathDate
    {
        IIsStillPay WithDeathDate(DateTime deathDate);

    }
    public interface IIsStillPay
    {
        ILastSalaryMonth WithIsStillPay(bool isStillPay);

    }
    public interface ILastSalaryMonth
    {
        IBuild WithLastSalaryMonth(DateTime  lastSalaryMonth);

    }

    public interface IBuild
    {
        EndServices Biuld();
    }
}