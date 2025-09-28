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
    public class invoicegenerationController : ApiController
    {
        public HttpResponseMessage Get()
        {
            DataTable table = new DataTable();

            string query = @"
                          select CustomerID, Customername,Item,Quantity,rate,GST,Totalamount from
                          dbo.invoicegeneration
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

        public string Post(invoicegeneration invoice)
        {
            try
            {
                DataTable table = new DataTable();

                string query = "insert into invoicegeneration values(@id ,@name ,@item,@quantity,@rate ,@gst,@amount)";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", invoice.CustomerID);
                cmd.Parameters.AddWithValue("@name", invoice.Customername);
                cmd.Parameters.AddWithValue("@item", invoice.Item);
                cmd.Parameters.AddWithValue("@quantity", invoice.Quantity);
                cmd.Parameters.AddWithValue("@rate", invoice.rate);
                cmd.Parameters.AddWithValue("@gst", invoice.GST);
                cmd.Parameters.AddWithValue("@amount", invoice.Totalamount);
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


        public string Put(invoicegeneration invoice)
        {
            try
            {
                DataTable table = new DataTable();


                string query = "update  invoicegeneration set Customername=@name,Item=@item,Quantity=@quantity,rate=@rate,GST=@gst,Totalamount=@amount Where CustomerID=@id";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", invoice.CustomerID);
                cmd.Parameters.AddWithValue("@name", invoice.Customername);
                cmd.Parameters.AddWithValue("@item", invoice.Item);
                cmd.Parameters.AddWithValue("@quantity", invoice.Quantity);
                cmd.Parameters.AddWithValue("@rate", invoice.rate);
                cmd.Parameters.AddWithValue("@gst", invoice.GST);
                cmd.Parameters.AddWithValue("@amount", invoice.Totalamount);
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

                string query = "delete from invoicegeneration where CustomerID= @id";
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
