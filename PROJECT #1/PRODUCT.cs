using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT__1
{
    public class PRODUCT
    {
        public string Description { get; set; }
        public double Cost { get; set; }
        public int Number_Ordered { get; set; }

        public PRODUCT(string description, double cost)
        {
            Description = description;
            Cost = cost;
        }

    }
}
