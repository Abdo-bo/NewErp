using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class AssetFieldExtensions
    {
        public static IList<AssetFieldForm> ToFieldList(this IEnumerable<AssetGroupField> fields, IList<AssetFieldForm> forms)
            => fields.Select(f => new AssetFieldForm()
            {
                Type = f.Type,
                Name = f.Name,
                AssetGroupFieldId = f.AssetGroupFieldId,
                Options = f.Options,
                Value = forms.FirstOrDefault(form => form.AssetGroupFieldId == f.AssetGroupFieldId)?.Value
            }).ToList();

        public static IList<AssetFieldForm> ToFieldList(this IEnumerable<AssetGroupField> fields, IList<AssetFieldForm> forms, IEnumerable<AssetField> values)
        {
            var assinged = forms.Any(f => f.Value != null);

            return fields.Select(f => new AssetFieldForm()
            {
                Type = f.Type,
                Name = f.Name,
                AssetGroupFieldId = f.AssetGroupFieldId,
                Options = f.Options,
                Value = assinged
                    ? forms.FirstOrDefault(form => form.AssetGroupFieldId == f.AssetGroupFieldId)?.Value
                    : values.FirstOrDefault(a => a.AssetGroupFieldId == f.AssetGroupFieldId)?.Value
            }).ToList();
        }
    }
}