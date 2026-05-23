using EmployeeManagement.Repository;

var builder = WebApplication.CreateBuilder(args);

#region Add Services

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IEmployeeRepository,
    EmployeeRepository>();

#endregion

var app = builder.Build();

#region Configure HTTP Pipeline

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

#endregion

#region Route Configuration

app.MapControllerRoute(
    name: "default",
    pattern:
    "{controller=Employee}/{action=Index}/{id?}");

#endregion

app.Run();