using EmployeeManagement.Models;

namespace EmployeeManagement.Repository
{
    public interface IEmployeeRepository
    {
        Task SaveEmployeeAsync(Employee model);

        Task UpdateEmployeeAsync(Employee model);

        Task<Employee> GetEmployeeByIdAsync(int id);

        Task<List<Employee>> GetAllEmployeesAsync();
    }
}
