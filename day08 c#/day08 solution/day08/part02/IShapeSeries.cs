using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08.part02
{




   public interface IShapeSeries
    {
        double CurrentShapeArea { get; set; }
        void GetNextArea();
        void ResetSeries();
    }
    


}
