using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class Payment
    {
        public string method { get; set; }
        public List<Transactions> transactions { get; set; }
        public string status { get; set; }
    }

}
