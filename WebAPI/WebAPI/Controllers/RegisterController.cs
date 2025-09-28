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
   

        public class Registercontroller : ApiController
        {
            public string Post(Register reg)
            {
                try
                {
                    DataTable table = new DataTable();

                    string query = @"
                         insert into dbo.Register values ('" + reg.Username + @"','" + reg.Email + @"','" + reg.phonenumber + @"','" + reg.place + @"','" + reg.Password + @"')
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
        }
    }

