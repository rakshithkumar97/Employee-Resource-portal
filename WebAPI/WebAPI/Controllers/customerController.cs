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
    public class customerController : ApiController
    {
        public HttpResponseMessage Get()
        {
            DataTable table = new DataTable();

            string query = @"
                          select CustomerID, CustomerName, Customerphno ,City ,Address ,Pincode,Email,Vehicleno,Aadharno from
                          dbo.customer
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

        public string Post(customer cust)
        {
            try
            {
                DataTable table = new DataTable();

                string query = "insert into customer values(@id ,@name ,@phno,@City ,@Address,@Pincode,@Email, @no,@Aadharno)";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", cust.CustomerID);
                cmd.Parameters.AddWithValue("@name", cust.CustomerName);
                cmd.Parameters.AddWithValue("@phno", cust.Customerphno);
                cmd.Parameters.AddWithValue("@City", cust.City);
                cmd.Parameters.AddWithValue("@Address", cust.Address);
                cmd.Parameters.AddWithValue("@Pincode", cust.Pincode);
                cmd.Parameters.AddWithValue("@Email", cust.Email);
                cmd.Parameters.AddWithValue("@no", cust.Vehicleno);
                cmd.Parameters.AddWithValue("@Aadharno", cust.Aadharno);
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


        public string Put(customer cust)
        {
            try
            {
                DataTable table = new DataTable();


                string query = "update  customer set CustomerName=@name,Customerphno=@phno,City=@City,Address=@Address,Pincode=@Pincode,Email=@Email,Vehicleno=@no,Aadharno=@Aadharno Where CustomerID=@id";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", cust.CustomerID);
                cmd.Parameters.AddWithValue("@name", cust.CustomerName);
                cmd.Parameters.AddWithValue("@phno", cust.Customerphno);
                cmd.Parameters.AddWithValue("@City", cust.City);
                cmd.Parameters.AddWithValue("@Address", cust.Address);
                cmd.Parameters.AddWithValue("@Pincode", cust.Pincode);
                cmd.Parameters.AddWithValue("@Email", cust.Email);
                cmd.Parameters.AddWithValue("@no", cust.Vehicleno);
                cmd.Parameters.AddWithValue("@Aadharno", cust.Aadharno);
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

                string query = "delete from customer where CustomerID= @id" ;
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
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
