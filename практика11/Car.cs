using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика11
{
    internal class Car
    {

        private int speed;
        public string Model { get; init; } = "Unknown";

        public int Speed
        {
            get => speed;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Скорость не может быть отрицательной!");
                }
                else if (value > 300)
                {
                    Console.WriteLine("Скорость не может превышать 300!");
                }
                else
                {
                    speed = value;
                }
            }
        }

        public Car(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Drive()
        {
            Console.WriteLine($"{Model} едет со скоростью {Speed} км/ч.");
        }
    }
}
