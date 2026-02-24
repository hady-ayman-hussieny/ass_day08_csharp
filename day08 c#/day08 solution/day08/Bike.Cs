using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day08
{
    // Implementation for a Bike
    public class Bike : IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Bike: Engine started with a kickstart. Purr...");
        }

        public void StopEngine()
        {
            Console.WriteLine("Bike: Engine killed. Kickstand down.");
        }

    }
}
