using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;
using TrainingApp.Entities;

namespace TrainingApp.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(AppDbContext db, ILogger<EmployeeService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _db.Employees
            .AsNoTracking()
            .Include(e => e.Gender)
            .OrderBy(e => e.FullName)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees
            .Include(e => e.Gender)
            .FirstOrDefaultAsync(e => e.EmployeeID == id);
    }

    public async Task<List<Gender>> GetGendersAsync()
    {
        return await _db.Genders.AsNoTracking().OrderBy(g => g.GenderName).ToListAsync();
    }

    public async Task CreateAsync(Employee employee)
    {
        await ValidateAsync(employee);
        _db.Employees.Add(employee);
        await SaveHelper.SaveAsync(_db, _logger, "The employee could not be saved.");
    }

    public async Task UpdateAsync(Employee employee)
    {
        await ValidateAsync(employee);

        if (_db.Entry(employee).State == EntityState.Detached)
        {
            _db.Employees.Update(employee);
        }

        await SaveHelper.SaveAsync(_db, _logger, "The employee could not be updated.");
    }

    public async Task DeleteAsync(int id)
    {
        Employee? employee = await _db.Employees.FindAsync(id);
        if (employee is null)
        {
            throw new BusinessRuleException("The employee no longer exists.");
        }

        _db.Employees.Remove(employee);
        await SaveHelper.SaveAsync(_db, _logger, "The employee could not be deleted.");
    }

    private async Task ValidateAsync(Employee employee)
    {
        employee.FullName = employee.FullName.Trim();
        employee.Email = employee.Email.Trim();

        bool emailTaken = await _db.Employees.AnyAsync(e =>
            e.Email == employee.Email && e.EmployeeID != employee.EmployeeID);
        if (emailTaken)
        {
            throw new BusinessRuleException("An employee with this email already exists.");
        }

        bool genderExists = await _db.Genders.AnyAsync(g => g.GenderID == employee.GenderID);
        if (!genderExists)
        {
            throw new BusinessRuleException("The selected gender does not exist.");
        }
    }
}
