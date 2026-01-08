using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarySlipCalc.Data;
using SalarySlipCalc.Models;

namespace SalarySlipCalc.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HRController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;

            _userManager = userManager;
        }
        private static decimal CalculateNet(Employee e)
        {
            return e.BasicPay + e.Allowances + e.Bonuses - e.Deductions;
        }


        // List employees
        public async Task<IActionResult> Employees(string? searchName)
        {
            var query = _context.Employees
                .Include(e => e.IdentityUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                query = query.Where(e => e.FullName.Contains(searchName));
            }

            var employees = await query.ToListAsync();

            ViewBag.SearchName = searchName;

            return View(employees);
        }


        // Create
        public async Task<IActionResult> CreateEmployee()
        {
            var users = await _userManager.GetUsersInRoleAsync("Employee");

            ViewBag.Users = users
                .Where(u => !_context.Employees.Any(e => e.IdentityUserId == u.Id))
                .Select(u => new { u.Id, u.Email })
                .ToList();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if (!ModelState.IsValid)
                return await CreateEmployee();

            var exists = await _context.Employees.AnyAsync(e => e.IdentityUserId == employee.IdentityUserId);
            if (exists)
            {
                ModelState.AddModelError("", "This user already has an employee profile.");
                return await CreateEmployee();
            }

            employee.NetSalary = CalculateNet(employee);

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Employees));
        }


        // EDIT
        public async Task<IActionResult> EditEmployee(int ?id)
        {
            var emp = await _context.Employees
                .Include(e => e.IdentityUser)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> EditEmployee(Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);

            var existing = await _context.Employees.FindAsync(employee.Id);
            if (existing == null) return NotFound();

            // update only business fields
            existing.FullName = employee.FullName;
            existing.Department = employee.Department;
            existing.Position = employee.Position;
            existing.BasicPay = employee.BasicPay;
            existing.Allowances = employee.Allowances;
            existing.Bonuses = employee.Bonuses;
            existing.Deductions = employee.Deductions;
            existing.NetSalary = CalculateNet(existing);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Employees));
        }

      
        // DELETE
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var emp = await _context.Employees
                .Include(e => e.IdentityUser)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployeeConfirmed(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Employees));
        }

        // REPORT
        public async Task<IActionResult> Report(string? searchName, string? department)
        {
            var query = _context.Employees
                .Include(e => e.IdentityUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
                query = query.Where(e => e.FullName.Contains(searchName));

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(e => e.Department == department);

            var result = await query.ToListAsync();

            ViewBag.Departments = await _context.Employees
                .Select(e => e.Department)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            ViewBag.SearchName = searchName;
            ViewBag.SelectedDepartment = department;

            return View(result);
        }
    }
}