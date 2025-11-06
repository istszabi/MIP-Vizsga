using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class OrderItems
    {
        public string isbn { get; set; }
        public int qty { get; set; }
        public double unitPrice { get; set; }
        public double? discount { get; set; } 
    }

}
