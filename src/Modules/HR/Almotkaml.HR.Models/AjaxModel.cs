using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class AjaxModel 
    {
        public IEnumerable<CountryListItem> CountryList { get; set; } = new HashSet<CountryListItem>();
        public IEnumerable<CountryGridRow> CountryGrid { get; set; } = new HashSet<CountryGridRow>();

       public CountryModel CountryModel { get; set; } = new CountryModel();
        public int CountryId { get; set; }
        public string Name { get; set; }

    }
   

    //public class CountryGridRow
    //{
    //    public int CountryId { get; set; }
    //    public string Name { get; set; }
    //}

    //public class CountryListItem
    //{
    //    public int CountryId { get; set; }
    //    public string Name { get; set; }
    //}



}