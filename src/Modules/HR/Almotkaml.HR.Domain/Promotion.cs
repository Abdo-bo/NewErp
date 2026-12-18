using Almotkaml.HR.Domain.PromotionFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Domain
{
    
    public class Promotion
    {

        public static IDegreeHolder New()
        {
            return new PromotionBuilder();
        }
        public readonly string JobInfo;

        internal Promotion()
        {

        }
       // public ICollection<PromotionSetting> PromotionSettings { get; } = new HashSet<PromotionSetting>();
        public int PromotionId { get; private set; }
        public int EmployeeId { get; internal set; }
        public Employee Employee { get; internal set; }
        public int? Degree { get; internal set; }
        public int? JobId { get; internal set; }
        public Job Job { get; internal set; }
        public PromotionStatus PromotionStatus { get; internal set; }
        public int? PromotionSettingID { get; internal set; }
        public PromotionSetting PromotionSetting { get; internal set; }
        public string DecisionNumber { get; internal set; }
        public DateTime DecisionDate { get; internal set; }
        public int? Bouns { get; internal set; }
        public string Note { get; internal set; }
        public bool IsDefault { get; internal set; }

        public PromotionModifier Modify()
        {
            return new PromotionModifier(this);
        }

    }
}
