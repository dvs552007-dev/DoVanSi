using System;

namespace TemperatureConverter
{
    class Program
    {
        public static void Main(string[] args)
        {
            double celsius = Convert.ToSByte(Console.ReadLine());
            double kelvin = celsius + 273;
            double fahrenheit = celsius * 18 / 10 + 32;
            Console.WriteLine($"kelvin= {kelvin}");
            Console.WriteLine($"fahrenheit= {fahrenheit}");
        }
    }
}
