using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Employee
    {

        public long EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public long Employeephno { get; set; }
        public string Employeemail { get; set; }
        public long Employeesalary { get; set; }
        public string EmployeeDOJ { get; set; }
        public string EmployeeDepartment { get; set; }


    }
}