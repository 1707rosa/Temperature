using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Temperature.Class
{
    public class TemperaturaFahrenheit
    {
        public double Fahrenheit { get; set; }
        public double Celsius { get; set; }
        public void Convert()
        {
            this.Celsius = (Fahrenheit-32)* 5/9;
       
            Console.WriteLine($"The temperature you enter in Fahrenheit is: {Celsius}°C in celsius");

        }
    }
}
