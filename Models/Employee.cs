using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SalarySlipCalc.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string ?FullName { get; set; }
        public string ?Department { get; set; }
        public string ?Position { get; set; }

        public string? PhoneNumber { get; set; }   
        public string? Bio { get; set; }

        public decimal BasicPay { get; set; }
        public decimal Allowances { get; set; }
        public decimal Bonuses { get; set; }
        public decimal Deductions { get; set; }

        public decimal NetSalary { get; set; }

        public string ?IdentityUserId { get; set; }

        [ValidateNever]
        public IdentityUser ?IdentityUser { get; set; }

    }

}



