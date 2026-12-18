using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.HR.Business.Extensions
{
   
    public static class PromotionExtensions
    {

        public static IEnumerable<PromotionGridRow> ToGrid(this IEnumerable<Promotion> promotions)
           => promotions.Select(s => new PromotionGridRow()
           {

               PromotionId = s.PromotionId,
               EmployeeId = s.EmployeeId,
               EmployeeName =s.Employee .GetFullName (),
               Degree = s.Degree.ToString(),
               PromotionStatus = s.PromotionStatus,
               DecisionNumber = s.DecisionNumber,
               DecisionDate = s.DecisionDate.ToString ("yyyy/MM/dd"),
               Jobid = s.JobId,
               Note = s.Note,
               PromotionSettingID=s.PromotionSettingID??0,
               JobNunber =s.Employee .JobInfo .JobNumber.ToString (),
               Jobname = s.Job?.Name ?? "",
           });

        public static IList<PromotionGridRow> ToList(this IEnumerable<Promotion> promotions)
        => promotions.Select(s => new PromotionGridRow()
        { 
            Employee=s.Employee,
            PromotionId = s.PromotionId,
            EmployeeId = s.EmployeeId,
            EmployeeName = s.Employee.GetFullName(),
            //(ClampDegree)Enum.Parse(typeof(ClampDegree), model.Degree.ToString())
           Degree = s.Degree.ToString(),
            //Degree = s.Employee .JobInfo .SalayClassification  ==SalayClassification.Clamp ? (ClampDegree)Enum.Parse(typeof(ClampDegree), s.Degree.ToString()):s.Degree ,
            PromotionStatus = s.PromotionStatus,
            DecisionNumber = s.DecisionNumber,
            DecisionDate = s.DecisionDate.ToString("yyyy/MM/dd"),
            Jobid = s.JobId,
            Note = s.Note,
            Jobname = s.Job?.Name ?? "",
            PromotionSettingID = s.PromotionSettingID ?? 0,
            JobNunber = s.Employee.JobInfo.JobNumber.ToString(),
            
        }).ToList ();

        public static IEnumerable<SettlementGridRow> ToGrids(this IEnumerable<Promotion> promotions)
           => promotions.Select(s => new SettlementGridRow()
           {

               PromotionId = s.PromotionId,
               EmployeeId = s.EmployeeId,
               EmployeeName = s.Employee.GetFullName(),
               Degree = s.Degree,
               PromotionStatus = s.PromotionStatus,
               DecisionNumber = s.DecisionNumber,
               DecisionDate = s.DecisionDate.ToString("yyyy/MM/dd"),
               Jobid = s.JobId,
               Jobmame =s.Job?.Name ?? "",
               Note = s.Note,
               PromotionSettingID = s.PromotionSettingID ?? 0,
               JobNunber = s.Employee.JobInfo.JobNumber.ToString(),
               
           });

        public static IEnumerable<ExtraordinaryGridRow> ToGridExtraordinary(this IEnumerable<Promotion> promotions)
          => promotions.Select(s => new ExtraordinaryGridRow()
          {

              PromotionId = s.PromotionId,
              EmployeeId = s.EmployeeId,
              EmployeeName = s.Employee.GetFullName(),
              Degree = s.Degree,
              PromotionStatus = s.PromotionStatus,
              DecisionNumber = s.DecisionNumber,
              DecisionDate = s.DecisionDate.ToString("yyyy/MM/dd"),
              Jobid = s.JobId,
              Jobname = s.Job?.Name ?? "",
              Note = s.Note,
              PromotionSettingID = s.PromotionSettingID ?? 0,
              JobNunber = s.Employee.JobInfo.JobNumber.ToString(),
          });
    }
}
