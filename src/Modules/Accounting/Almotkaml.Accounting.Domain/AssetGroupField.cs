using System;

namespace Almotkaml.Accounting.Domain
{
    public class AssetGroupField
    {
        public static AssetGroupField New(string name, int assetGroupId, AssetFieldType type, string options)
        {
            Check.NotEmpty(name, nameof(name));
            Check.MoreThanZero(assetGroupId, nameof(assetGroupId));

            if (type == 0)
                throw new ArgumentOutOfRangeException(nameof(type));

            return new AssetGroupField()
            {
                Name = name,
                AssetGroupId = assetGroupId,
                Type = type,
                Options = options,
            };
        }
        public static AssetGroupField New(string name, AssetGroup assetGroup, AssetFieldType type, string options)
        {
            Check.NotEmpty(name, nameof(name));
            Check.NotNull(assetGroup, nameof(assetGroup));

            if (type == 0)
                throw new ArgumentOutOfRangeException(nameof(type));

            return new AssetGroupField()
            {
                Name = name,
                AssetGroupId = assetGroup.AssetGroupId,
                AssetGroup = assetGroup,
                Type = type,
                Options = options,
            };
        }
        private AssetGroupField()
        {

        }
        public int AssetGroupFieldId { get; private set; }
        public string Name { get; private set; }
        public int AssetGroupId { get; private set; }
        public AssetGroup AssetGroup { get; private set; }
        public AssetFieldType Type { get; private set; }
        public string Options { get; set; }

        public void Modify(string name, AssetFieldType type, string options)
        {
            Check.NotEmpty(name, nameof(name));

            if (type == 0)
                throw new ArgumentOutOfRangeException(nameof(type));

            Name = name;
            Type = type;
            Options = options;
        }
    }
}