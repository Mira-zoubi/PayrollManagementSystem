using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalarySlipCalc.Models;

namespace SalarySlipCalc.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public DbSet<Employee> Employees { set; get; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}

