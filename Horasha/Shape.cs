using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horasha
{
    internal class Shape
    {
        public String Name { get; set; }
        public Shape(string name) { Name = name; }
        public virtual double CalculateArea ()
        {
            return 0;
        }
        public virtual double CalculatePerimeter()
        {
            return 0;
        }
    }
}
