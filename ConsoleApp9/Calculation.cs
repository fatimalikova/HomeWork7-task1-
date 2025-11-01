using System;

namespace ConsoleApp9
{
    public static class Calculation
    {
        public static (bool Success, double Result, string ErrorMessage) Calculator(string aStr, string bStr, char op)
        {
            if (!double.TryParse(aStr, out var a)) return (false, 0, "First input is not a valid number.");
            if (!double.TryParse(bStr, out var b)) return (false, 0, "Second input is not a valid number.");

            return op switch
            {
                '+' => (true, a + b, null),
                '-' => (true, a - b, null),
                '*' => (true, a * b, null),
                '/' => b == 0 ? (false, 0, "Division by zero.") : (true, a / b, null),
                _ => (false, 0, "Invalid operation."),
            };
        }
    }
}