using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Domain.Entities.Reporting
{
    [NotMapped]
    public class ReportResultClientWisePerformance
    {
        public string Code { get; set; }
        public string Names { get; set; }
        public string Designation {  get; set; }
        public DateTime JoiningDate { get; set; }
        public string Department { get; set; }
        public string Supervisor { get; set; }
        public string LeadSupervisor { get; set; }
        public decimal Week1 { get; set; }
        public decimal Week2 { get; set; }
        public decimal Week3 { get; set; }
        public decimal Week4 { get; set; }
        public decimal Week5 { get; set; }
        public decimal Average { get; set; }
    }
}
