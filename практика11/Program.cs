using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("BMW", 150);
            car.Drive();
            car.Speed = 400;
            car.Drive();
            car.Speed = -50;
            car.Drive();
            Console.ReadLine();
        }
    }
}
