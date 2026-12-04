using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClientUnitConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Service1Client client = new Service1Client();
            Console.Write("Enter the value in Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine());
            double fahrenheit = client.CelsiusToFahrenheit(celsius);
            Console.WriteLine($"{celsius}°C is equal to {fahrenheit}°F");

        }
    }
}
