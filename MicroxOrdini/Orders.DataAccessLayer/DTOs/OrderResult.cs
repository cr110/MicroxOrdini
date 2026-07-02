using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders.DataAccessLayer.DTOs
{
    public class OrderResult
    {
        public string OrderId { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
    }
}
