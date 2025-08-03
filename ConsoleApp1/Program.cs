namespace ConsoleApp1;

class Program
{
    static decimal Factorial(int n)
    {
        if (n < 0) throw new ArgumentException("n должно быть положительным");
        decimal result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
    
    static decimal Calculate(int n)
    {
        if (n <= 1) throw new ArgumentException("n должно быть больше 1");
        
        decimal numerator = 0;
        for (int k = 1; k <= n; k++)
        {
            numerator += Factorial(k);
        }
        
        decimal denominator = Factorial(n);
        return numerator / denominator;
    }

    static void Main()
    {
        for (int n = 2; n <= 20; n++)
        {
            decimal un = Calculate(n);
            Console.WriteLine($"{n}\t{un:0.000000}");
        }

    }
}