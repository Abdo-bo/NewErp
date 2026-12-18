using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
   public interface IUserActivityBusiness
    {
        UserActivityModel Index();
        bool Search(UserActivityModel model);

        void Refresh(UserActivityModel model);
    }
}
