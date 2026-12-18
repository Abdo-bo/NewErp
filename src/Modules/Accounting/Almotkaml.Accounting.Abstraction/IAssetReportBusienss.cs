using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAssetReportBusienss
    {
        AssetReportModel Index();
        bool Search(AssetReportModel model);
        bool CreateEntry(AssetReportModel model);
    }
}