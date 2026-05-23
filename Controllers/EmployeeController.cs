using EmployeeManagement.Models;
using EmployeeManagement.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public EmployeeController(
            IEmployeeRepository repository,
            IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        // ─────────────────────────────────────────────────────
        // Shared photo-upload helper — avoids duplicating code
        // ─────────────────────────────────────────────────────
        private async Task<string?> SavePhotoAsync(IFormFile? photo)
        {
            if (photo == null) return null;

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "UploadedImages");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString()
                              + Path.GetExtension(photo.FileName);
            string filePath = Path.Combine(uploadsFolder, fileName);

            using FileStream stream = new FileStream(filePath, FileMode.Create);
            await photo.CopyToAsync(stream);

            return "/UploadedImages/" + fileName;
        }

        // ─────────────────────────────────────────────────────
        // Shared salary-calculation helper
        // ─────────────────────────────────────────────────────
        private static void CalculateSalary(EmployeeViewModel model)
        {
            foreach (var salary in model.SalaryDetails)
            {
                salary.HRA = salary.Basic * 0.10m;
                salary.Travel = salary.Basic * 0.05m;
            }
        }

        // ─────────────────────────────────────────────────────
        // Shared ViewModel → Employee mapper
        // ─────────────────────────────────────────────────────
        private static Employee MapToEmployee(EmployeeViewModel model) => new Employee
        {
            EmployeeId = model.EmployeeId,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Gender = model.Gender,
            // .Value is safe here — ModelState ensures it is non-null by this point
            DateOfBirth = model.DateOfBirth!.Value,
            PhotoPath = model.PhotoPath,
            Address = model.Address,
            SalaryDetails = model.SalaryDetails
        };

        #region Index

        public async Task<IActionResult> Index()
        {
            var employees = await _repository.GetAllEmployeesAsync();
            return View(employees);
        }

        #endregion

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            // Extra guard: reject if any salary row has a default/zero date
            // (catches cases where browser date validation is bypassed)
            foreach (var s in model.SalaryDetails)
            {
                if (s.FromDate == default || s.ToDate == default)
                {
                    ModelState.AddModelError(string.Empty,
                        "All salary rows must have valid From Date and To Date.");
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Upload new photo if provided
                var newPhoto = await SavePhotoAsync(model.PhotoFile);
                if (newPhoto != null) model.PhotoPath = newPhoto;

                CalculateSalary(model);

                await _repository.SaveEmployeeAsync(MapToEmployee(model));

                TempData["Success"] = "Employee saved successfully.";

                // ── Redirect to the employee list ──
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();

            var model = new EmployeeViewModel
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Gender = employee.Gender,
                DateOfBirth = employee.DateOfBirth,   // DateTime → DateTime?  (implicit)
                PhotoPath = employee.PhotoPath,
                Address = employee.Address,
                SalaryDetails = employee.SalaryDetails
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeViewModel model)
        {
            foreach (var s in model.SalaryDetails)
            {
                if (s.FromDate == default || s.ToDate == default)
                {
                    ModelState.AddModelError(string.Empty,
                        "All salary rows must have valid From Date and To Date.");
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var newPhoto = await SavePhotoAsync(model.PhotoFile);
                if (newPhoto != null) model.PhotoPath = newPhoto;

                CalculateSalary(model);

                await _repository.UpdateEmployeeAsync(MapToEmployee(model));

                TempData["Success"] = "Employee updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }
        #region Details

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employee =
                await _repository.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        #endregion
        #endregion
    }
}
