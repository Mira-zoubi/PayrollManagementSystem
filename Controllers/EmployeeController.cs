using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalarySlipCalc.Data;
using SalarySlipCalc.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SalarySlipCalc.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

            return View(employee);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Employee input)
        {
            var user = await _userManager.GetUserAsync(User);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

            if (employee == null)
            {
                TempData["Error"] = "Employee profile not found.";
                return RedirectToAction(nameof(Profile));
            }

            employee.FullName = input.FullName;
            employee.PhoneNumber = input.PhoneNumber;
            employee.Bio = input.Bio;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile has been updated successfully.";

            return RedirectToAction(nameof(Profile));
        }


        public async Task<IActionResult> MySalary()
        {
            var user = await _userManager.GetUserAsync(User);
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

            return View(employee);
        }
    }

}

