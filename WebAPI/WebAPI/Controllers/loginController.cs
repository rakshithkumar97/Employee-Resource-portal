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
    public class loginController : ApiController
    {
        public Boolean Post(login log)
        {
            try
            {
                DataTable table = new DataTable();

               
                string query = "SELECT Password FROM Register WHERE Username = @userid and Password = @password";
                var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ERP"].ConnectionString);

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@userid", log.Username);
                cmd.Parameters.AddWithValue("@password", log.Password);
                
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.Text;
                    da.Fill(table);
                    if (table.Rows.Count != 0)
                    {                       

                        return true;
                    }
                }
              
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }
    }
}