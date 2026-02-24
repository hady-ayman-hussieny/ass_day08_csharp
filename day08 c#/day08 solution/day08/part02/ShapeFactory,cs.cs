using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{
    public static class ShapeFactory
    {
        public static GeometricShape CreateShape(string shapeType, double d1, double d2)
        {
            return shapeType.ToLower() switch
            {
                "rectangle" => new Rectangle { Dimension1 = d1, Dimension2 = d2 },
                "triangle" => new Triangle { Dimension1 = d1, Dimension2 = d2 },
                _ => throw new ArgumentException("Invalid shape type")
            };
        }
    }
}
