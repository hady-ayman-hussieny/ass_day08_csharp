using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{
    public class CircleSeries : IShapeSeries
    {
        private int currentRadius = 0;
        public double CurrentShapeArea { get; set; }

        public void GetNextArea()
        {
            currentRadius++;
            CurrentShapeArea = Math.PI * currentRadius * currentRadius;
        }

        public void ResetSeries()
        {
            currentRadius = 0;
            CurrentShapeArea = 0;
        }


           
        void PrintTenShapes(IShapeSeries series)
        {
            series.ResetSeries();
            for (int i = 0; i < 10; i++)
            {
                series.GetNextArea();
                Console.WriteLine(series.CurrentShapeArea);
            }
        }
    }
}
