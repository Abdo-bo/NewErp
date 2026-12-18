using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Almotkaml.HR.Domain
{
    public class PremiumDto
    {
        public Premium Premium { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Value { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal AllValue { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PartOfvalue { get; set; }
        public int IsAvance { get; set; }
        public int ValueIncpect { get; set; }
        public ISAdvancePremmium ISAdvancePremmium { get; set; }
        public IsTemporary IsTemporary { get; set; }
        public IsSubject IsSubject { get; set; }
        public DateTime MonthDate { get; set; }

    }

}