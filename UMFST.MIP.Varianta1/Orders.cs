using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class Orders
    {

        public string id { get; set; }
        public string date { get; set; }
        public Customer customer { get; set; }
        public List<OrderItems> items { get; set; }
        public PaymentInfo payment { get; set; }
        public string status { get; set; }
    }
}
