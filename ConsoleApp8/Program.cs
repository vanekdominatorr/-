using System;

class Program
{
   
    static double Calculate(double a, double b, Func<double, double, double> operation)
    {
        return operation(a, b);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("--- Универсальный калькулятор ---");

     
        Console.WriteLine("Введите первое число:");
        double firstNumber = double.Parse(Console.ReadLine());

        Console.WriteLine("Введите второе число:");
        double secondNumber = double.Parse(Console.ReadLine());

     
        Console.WriteLine("--- Результаты вычислений ---");

       
        double sum = Calculate(firstNumber, secondNumber, (x, y) => x + y);
        Console.WriteLine($"Сложение: {sum}");

       
        double difference = Calculate(firstNumber, secondNumber, (x, y) => x - y);
        Console.WriteLine($"Вычитание: {difference}");

       
        double product = Calculate(firstNumber, secondNumber, (x, y) => x * y);
        Console.WriteLine($"Умножение: {product}");

        
        double quotient = Calculate(firstNumber, secondNumber, (x, y) => x / y);
        Console.WriteLine($"Деление: {quotient}");
    }
}