using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public override double GetArea() => Math.PI * Math.Pow(Radius, 2);
    }
}
