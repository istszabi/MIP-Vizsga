using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class Store
    {
        public string id { get; set; }
        public string name { get; set; }
        public string currency { get; set; }

        public Address address { get; set; }

        public List<Employees> employees { get; set; }
    }
}
