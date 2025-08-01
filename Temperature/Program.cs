using Temperature.Class;
namespace Temperature
{
    internal class Program
    {
        static void Main(string[] args)
        {
           TemperaturaFahrenheit temp= new TemperaturaFahrenheit();
            Console.WriteLine("Enter temperature in Fahrenheit: ");
            var input = Console.ReadLine();

            temp.Fahrenheit = double.Parse(input);
            temp.Convert();

            TemperaturaCelsius tempC =new TemperaturaCelsius();
            Console.WriteLine("Enter temperature in Celsius: ");
            var inputC = Console.ReadLine();
            tempC.temperaturaCelsius = double.Parse(inputC);
            tempC.ConvertCelsiusToFahrenheit();
        }
    }
}