namespace Almotkaml.Accounting.Domain
{
    public class AssetField
    {
        public static AssetField New(int assetGroupFieldId, int assetId, string value)
        {
            Check.MoreThanZero(assetGroupFieldId, nameof(assetGroupFieldId));
            Check.MoreThanZero(assetId, nameof(assetId));

            return new AssetField()
            {
                AssetGroupFieldId = assetGroupFieldId,
                AssetId = assetId,
                Value = value,
            };
        }
        public static AssetField New(AssetGroupField assetGroupField, Asset asset, string value)
        {
            Check.NotNull(assetGroupField, nameof(assetGroupField));
            Check.NotNull(asset, nameof(asset));

            return new AssetField()
            {
                AssetGroupFieldId = assetGroupField.AssetGroupFieldId,
                AssetGroupField = assetGroupField,
                AssetId = asset.AssetId,
                Asset = asset,
                Value = value,
            };
        }
        private AssetField()
        {

        }
        public int AssetGroupFieldId { get; private set; }
        public AssetGroupField AssetGroupField { get; private set; }
        public int AssetId { get; private set; }
        public Asset Asset { get; private set; }
        public string Value { get; private set; }

        public void Modify(string value) => Value = value;
    }
}