using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace CalculatorApp
{
    public class Calculation : ICalculation
    {
        public double Calculate(double num1, double num2, char operation)
        {
            switch (operation)
            {
                case '+':
                    return num1 + num2;

                case '-':
                    return num1 - num2;

                case '*':
                    return num1 * num2;

                case '/':
                    if (num2 == 0)
                        throw new DivideByZeroException("0-a bölmək olmaz.");
                    return num1 / num2;

                default:
                    throw new InvalidOperationException("Düzgün olmayan emeliyyat.");
            }
        }
    }
}
