using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class customer
    {

        public long CustomerID { get; set; }
        public string CustomerName { get; set; }
        public long Customerphno { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public long Pincode { get; set; }
        public string Email { get; set; }
        public string Vehicleno { get; set; }
        public long Aadharno { get; set; }

    }
}