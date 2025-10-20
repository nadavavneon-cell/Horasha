using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horasha
{
    internal class Circle
    {
        private double radius;
        public double Radius
        {
            get { return radius; }
            set
            {
                if (radius <= 0) throw new ArgumentOutOfRangeException("must be positive");
                radius = value;
            }
        }
        public Circle (double radius):base("circle")
        {
            Radius = radius;
        }
        public override double CalculateArea()
        {
            return Radius*Math.PI;
        }
    }
}
