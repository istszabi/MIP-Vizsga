using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class Root
    {
        public Store store { get; set; }
        public List<Author> authors { get; set; }
        public List<Books> books { get; set; }
        public List<Orders> orders { get; set; }
        public List<Payment> payments { get; set; }
        public Meta meta { get; set; }
    }
}
