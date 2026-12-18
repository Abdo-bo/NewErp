
using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface ICustodyBusiness
    {
        CustodyIndexModel Index();
        CustodyFormModel Prepare();
        CustodyFormModel Find(long id);
        void Refresh(CustodyFormModel model);
        bool Save(CustodyFormModel model);
        bool SelectDetail(CustodyFormModel model);
        bool DeleteDetail(CustodyFormModel model);
        bool Delete(CustodyFormModel model);
        bool Close(long id);
        bool Close(CustodyFormModel model);
        bool Reopen(long id);
        bool Reopen(CustodyFormModel model);
        bool Deport(long id);
        bool Deport(CustodyFormModel model);
        CustodyReportModel Report();
        bool Report(CustodyReportModel model);
    }
}