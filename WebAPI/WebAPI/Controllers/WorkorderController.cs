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
    public class WorkorderController : ApiController
    {
        public HttpResponseMessage Get()
        {
            DataTable table = new DataTable();

            string query = @"
                          select customerID, Item,Quantity,DurationDate,Workorderno from
                          dbo.Workorder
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

        public string Post(Workorder work)
        {
            try
            {
                DataTable table = new DataTable();

                string query = "insert into Workorder values(@id ,@item ,@quantity,@date ,@no)";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", work.customerID);
                cmd.Parameters.AddWithValue("@item", work.Item);
                cmd.Parameters.AddWithValue("@quantity", work.Quantity);
                cmd.Parameters.AddWithValue("@date", work.DurationDate);
                cmd.Parameters.AddWithValue("@no",work .Workorderno);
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


        public string Put(Workorder work)
        {
            try
            {
                DataTable table = new DataTable();


                string query = "update  Workorder set Item=@item,Quantity=@quantity,DurationDate=@date,Workorderno=@no Where customerID=@id";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", work.customerID);
                cmd.Parameters.AddWithValue("@item", work.Item);
                cmd.Parameters.AddWithValue("@quantity", work.Quantity);
                cmd.Parameters.AddWithValue("@date", work.DurationDate);
                cmd.Parameters.AddWithValue("@no", work.Workorderno);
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

                string query = "delete from Workorder where customerID= @id";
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

   