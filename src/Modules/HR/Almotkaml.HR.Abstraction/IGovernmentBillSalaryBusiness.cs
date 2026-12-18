using Almotkaml.Business;
using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IGovernmentBillSalaryBusiness : ISimpleBusiness<GovernmentBillSalaryModel, int>
    {
        GovernmentBillIndexModel Index();
        GovernmentBillSalaryModel Prepare(GovernmentBillSalaryModel model);
        bool DeleteImage(long billSalaryImageId);
        GovernmentBillSalaryModel Find(long id);
        byte[] LoadImage(long billSalaryImageId);
        bool Save(GovernmentBillSalaryModel model);
        bool Search(GovernmentBillIndexModel model);
        bool Deport(GovernmentBillSalaryModel model);
        bool DeleteDetail(GovernmentBillSalaryModel model);
        bool EditDetail(GovernmentBillSalaryModel model);
    }
}