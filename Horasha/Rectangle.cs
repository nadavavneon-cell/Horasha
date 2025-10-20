using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horasha
{
    internal class Rectangle:Shape
    {
        public double length;
        public double width;
        public double Width {
            get { return width; } 
            set { if (value <= 0) {
                    throw new ArgumentOutOfRangeException("width must be positive"); }
                        width=value; } 
        }
        
                public double Length
        {
            get { return length; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("must be positive");
                }
                length = value;
            }
        }
    
        public Rectangle(double w,double l):base("rectangle")
        {
            Width = w;
            Length = l;
        }
        public override double CalculateArea()
        {
            return Length*Width;
        }
        public override double CalculatePerimeter()
        {
            return 2*(Length+Width);
        }
    }
}
