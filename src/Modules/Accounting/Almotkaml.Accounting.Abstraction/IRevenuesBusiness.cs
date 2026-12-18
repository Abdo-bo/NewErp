using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IRevenuesBusiness
    {
        RevenuesModel Index();
        RevenuesModel Index(int bankAccountId);
        void Refresh(RevenuesModel model);
        bool Save(RevenuesModel model);
        bool Select(RevenuesModel model);
        bool Delete(RevenuesModel model);
        bool Close(int id);
        RevenuesModel Prepare();
    }
}