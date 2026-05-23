using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; } = string.Empty;

        // ── FIX: nullable so an empty date input gives null, not DateTime.MinValue ──
        [Required(ErrorMessage = "Date Of Birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateTime? DateOfBirth { get; set; }

        public string? PhotoPath { get; set; }

        public IFormFile? PhotoFile { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        public List<SalaryDetail> SalaryDetails { get; set; } = new();

        public List<SelectListItem> GenderList { get; set; } = new()
        {
            new SelectListItem { Text = "Male",   Value = "Male"   },
            new SelectListItem { Text = "Female", Value = "Female" },
            new SelectListItem { Text = "Other",  Value = "Other"  }
        };
    }
}
