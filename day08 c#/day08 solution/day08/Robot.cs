using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    public class Robot : IWalkable
    {
        // 1. Class-specific method (Public)
        public void Walk()
        {
            Console.WriteLine("Robot: Moving on hydraulic treads at 5mph.");
        }

       
        void IWalkable.Walk()
        {
            Console.WriteLine("IWalkable: Executing standard bipedal gait sequence.");
        }
    }
}
