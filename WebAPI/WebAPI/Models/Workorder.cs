using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class Workorder
    {
        public long customerID { get; set; }
        public string Item { get; set; }
        public string Quantity { get; set; }
        public string DurationDate { get; set; }
        public long Workorderno { get; set; }
    }
}