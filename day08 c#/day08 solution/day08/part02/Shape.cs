using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{




    public class Shape : IComparable<Shape>
    {
        public string Name { get; set; }
        public double Area { get; set; }

        public int CompareTo(Shape other)
        {
            if (other == null) return 1;
            return this.Area.CompareTo(other.Area);
        }

        public override string ToString() => $"{Name} (Area: {Area:F2})";
    }


}
