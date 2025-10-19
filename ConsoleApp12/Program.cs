using ConsoleApp12;
using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ICalculation calculator = new Calculation();

            try
            {
                Console.Write("1-ci ededi daxil et: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Emeliyyatı daxil et (+, -, *, /): ");
                char operation = Convert.ToChar(Console.ReadLine());

                Console.Write("2-ci ededi daxil et: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double result = calculator.Calculate(num1, num2, operation);

                Console.WriteLine($"Netice: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta: {ex.Message}");
            }
        }
    }
}
