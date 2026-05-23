using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task SaveEmployeeAsync(Employee model)
        {
            using SqlConnection con = GetConnection();

            using SqlCommand cmd =
                new SqlCommand("USP_InsertEmployee", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FirstName", model.FirstName);

            cmd.Parameters.AddWithValue("@LastName", model.LastName);

            cmd.Parameters.AddWithValue("@Gender", model.Gender);

            cmd.Parameters.AddWithValue("@DateOfBirth", model.DateOfBirth);

            cmd.Parameters.AddWithValue("@PhotoPath",
                model.PhotoPath ?? "");

            cmd.Parameters.AddWithValue("@Address", model.Address);

            DataTable dt = CreateSalaryDataTable(model.SalaryDetails);

            SqlParameter tvp =
                cmd.Parameters.AddWithValue("@SalaryDetails", dt);

            tvp.SqlDbType = SqlDbType.Structured;

            tvp.TypeName = "EmployeeSalaryType";

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateEmployeeAsync(Employee model)
        {
            using SqlConnection con = GetConnection();

            using SqlCommand cmd =
                new SqlCommand("USP_UpdateEmployee", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeId",
                model.EmployeeId);

            cmd.Parameters.AddWithValue("@FirstName",
                model.FirstName);

            cmd.Parameters.AddWithValue("@LastName",
                model.LastName);

            cmd.Parameters.AddWithValue("@Gender",
                model.Gender);

            cmd.Parameters.AddWithValue("@DateOfBirth",
                model.DateOfBirth);

            cmd.Parameters.AddWithValue("@PhotoPath",
                model.PhotoPath ?? "");

            cmd.Parameters.AddWithValue("@Address",
                model.Address);

            DataTable dt = CreateSalaryDataTable(model.SalaryDetails);

            SqlParameter tvp =
                cmd.Parameters.AddWithValue("@SalaryDetails", dt);

            tvp.SqlDbType = SqlDbType.Structured;

            tvp.TypeName = "EmployeeSalaryType";

            await con.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            Employee employee = new Employee();

            employee.SalaryDetails = new List<SalaryDetail>();

            using SqlConnection con = GetConnection();

            using SqlCommand cmd =
                new SqlCommand("USP_GetEmployeeById", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeId", id);

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                employee.EmployeeId =
                    Convert.ToInt32(reader["EmployeeId"]);

                employee.FirstName =
                    reader["FirstName"].ToString() ?? "";

                employee.LastName =
                    reader["LastName"].ToString() ?? "";

                employee.Gender =
                    reader["Gender"].ToString() ?? "";

                employee.DateOfBirth =
                    Convert.ToDateTime(reader["DateOfBirth"]);

                employee.PhotoPath =
                    reader["PhotoPath"].ToString();

                employee.Address =
                    reader["Address"].ToString() ?? "";

                employee.SalaryDetails.Add(new SalaryDetail
                {
                    SalaryId =
                        Convert.ToInt32(reader["SalaryId"]),

                    FromDate =
                        Convert.ToDateTime(reader["FromDate"]),

                    ToDate =
                        Convert.ToDateTime(reader["ToDate"]),

                    Basic =
                        Convert.ToDecimal(reader["Basic"]),

                    HRA =
                        Convert.ToDecimal(reader["HRA"]),

                    Travel =
                        Convert.ToDecimal(reader["Travel"])
                });
            }

            return employee;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = new();

            using SqlConnection con = GetConnection();

            using SqlCommand cmd =
                new SqlCommand("USP_GetAllEmployees", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                employees.Add(new Employee
                {
                    EmployeeId =
                        Convert.ToInt32(reader["EmployeeId"]),

                    FirstName =
                        reader["FirstName"].ToString() ?? "",

                    LastName =
                        reader["LastName"].ToString() ?? "",

                    Gender =
                        reader["Gender"].ToString() ?? "",

                    DateOfBirth =
                        Convert.ToDateTime(reader["DateOfBirth"]),

                    PhotoPath =
                        reader["PhotoPath"].ToString(),

                    Address =
                        reader["Address"].ToString() ?? ""
                });
            }

            return employees;
        }

        private DataTable CreateSalaryDataTable(
            List<SalaryDetail> salaryDetails)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("FromDate", typeof(DateTime));

            dt.Columns.Add("ToDate", typeof(DateTime));

            dt.Columns.Add("Basic", typeof(decimal));

            dt.Columns.Add("HRA", typeof(decimal));

            dt.Columns.Add("Travel", typeof(decimal));

            foreach (var item in salaryDetails)
            {
                dt.Rows.Add(
                    item.FromDate,
                    item.ToDate,
                    item.Basic,
                    item.HRA,
                    item.Travel
                );
            }

            return dt;
        }
    }
}