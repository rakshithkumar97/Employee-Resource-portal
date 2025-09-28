using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class invoicegeneration
    {
        public long CustomerID { get; set; }
        public string Customername { get; set; }
        public string Item { get; set; }
        public string Quantity { get; set; }
        public long rate { get; set; }
        public long GST { get; set; }
        public long Totalamount { get; set; }

    }
}