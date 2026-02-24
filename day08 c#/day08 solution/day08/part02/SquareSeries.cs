using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{
    public class SquareSeries : IShapeSeries
    {
        private int currentSide = 0;
        public double CurrentShapeArea { get; set; }

        public void GetNextArea()
        {
            currentSide++;
            CurrentShapeArea = currentSide * currentSide;
        }

        public void ResetSeries()
        {
            currentSide = 0;
            CurrentShapeArea = 0;
        }
    }
}
