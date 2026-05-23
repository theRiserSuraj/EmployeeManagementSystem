using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class SalaryDetail
    {
        public int SalaryId { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "From Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "To Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime ToDate { get; set; }

        [Required(ErrorMessage = "Basic Salary is required.")]
        [Range(1, 999999999)]
        public decimal Basic { get; set; }

        public decimal HRA { get; set; }

        public decimal Travel { get; set; }

        public decimal TotalSalary =>
            Basic + HRA + Travel;
    }
}