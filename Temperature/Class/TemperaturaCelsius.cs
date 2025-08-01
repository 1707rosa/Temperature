using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature.Class
{
    public class TemperaturaCelsius
    {
        public double temperaturaCelsius { get; set; }
        public double temperaturaFahrenheit { get; set; }

        public void ConvertCelsiusToFahrenheit()
        {
            this.temperaturaFahrenheit = (temperaturaCelsius * 9 / 5) + 32;
            Console.WriteLine($"The temperature you entered in Celsius is: {temperaturaFahrenheit}°F in Fahrenheit");
        }
    }
}
