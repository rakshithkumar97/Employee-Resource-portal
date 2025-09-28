using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using WebAPI.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace WebAPI.Controllers
{
    public class EmployeeController : ApiController
    {

        public HttpResponseMessage Get()
        {
            DataTable table = new DataTable();

            string query = @"
                          select EmployeeID, EmployeeName ,Employeephno ,Employeemail ,Employeesalary,EmployeeDOJ,EmployeeDepartment from
                          dbo.Employee 
                          ";

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString))
            using (var cmd = new SqlCommand(query, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                da.Fill(table);
            }

            return Request.CreateResponse(HttpStatusCode.OK, table);
        }

        public string Post(Employee emp)
        {
            try
            {
                DataTable table = new DataTable();

                string query = @"
                         insert into dbo.Employee values ('" + emp.EmployeeID + @"','" + emp.EmployeeName + @"','" + emp.Employeephno + @"','" + emp.Employeemail + @"','" + emp.Employeesalary + @"','" + emp.EmployeeDOJ + @"','" + emp.EmployeeDepartment + @"')
                          ";

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString))
                using (var cmd = new SqlCommand(query, con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.Text;
                    da.Fill(table);
                }

                return "Added Successfully";
            }
            catch (Exception)
            {

                return "Failed to Add";
            }
        }


        public string Put(Employee emp)
        {
            try
            {
                DataTable table = new DataTable();

                string query = @"
                  update dbo.Employee set EmployeeName = '" + emp.EmployeeName + @"',
                                             Employeephno = '" + emp.Employeephno + @"',
                                             Employeemail = '" + emp.Employeemail + @"',
                                             Employeesalary = '" + emp.Employeesalary + @"',
                                             EmployeeDOJ = '" + emp.EmployeeDOJ + @"',
                                             EmployeeDepartment = '" + emp.EmployeeDepartment + @"'
                                          where EmployeeID = " + emp.EmployeeID + @"
                          ";

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString))
                using (var cmd = new SqlCommand(query, con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.Text;
                    da.Fill(table);
                }

                return "Updated Successfully";
            }
            catch (Exception)
            {

                return "Failed to Update";
            }
        }


        public string Delete(int id)
        {
            try
            {
                DataTable table = new DataTable();

                string query = @"
                  delete from dbo.Employee where EmployeeID = " + id;

                using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString))
                using (var cmd = new SqlCommand(query, con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.Text;
                    da.Fill(table);
                }

                return "Deleted Successfully";
            }
            catch (Exception)
            {

                return "Failed to delete";
            }
        }
    }
}
