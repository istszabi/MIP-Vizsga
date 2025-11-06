using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFST.MIP.Varianta1
{
    public class Books
    {
        public string isbn { get; set; }
        public string title { get; set; }
        public string authorId { get; set; }
        public double price { get; set; }
        public int stock { get; set; }
        public List<string> categories { get; set; }
        public Dimensions dimensions { get; set; }
        public Weight weight { get; set; }

    }

    public class Dimensions
    {
        public double w { get; set; }
        public double h { get; set; }
        public double d { get; set; }
        public string unit { get; set; }
    }

    public class Weight
    {
        public double value { get; set; }
        public string unit { get; set; }
    }
}
