using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{
    public class Triangle : GeometricShape
    {
        public override double CalculateArea() => 0.5 * Dimension1 * Dimension2;
        public override double Perimeter => Dimension1 + Dimension2 + Math.Sqrt(Math.Pow(Dimension1, 2) + Math.Pow(Dimension2, 2));
    }
}
