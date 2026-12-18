using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class PositionExtensions
    {
        public static IEnumerable<PositionListItem> ToList(this IEnumerable<Position> countries)
           => countries.Select(d => new PositionListItem()
           {
               Name = d.Name,
               PositionId = d.PositionId
           });

        public static IEnumerable<PositionGridRow> ToGrid(this IEnumerable<Position> countries)
    => countries.Select(f => new PositionGridRow()
    {
        Name = f.Name,
        PositionId = f.PositionId

    });

    }
}
