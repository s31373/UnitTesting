namespace Calculator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Calculator Demonstration\n");

        DemonstrateOperation(10, 5, "+");
        DemonstrateOperation(10, 5, "-");
        DemonstrateOperation(10, 5, "*");
        DemonstrateOperation(10, 5, "/");

        Console.WriteLine("\nEdge Cases\n");

        Console.WriteLine("Attempting to divide by zero:");
        try
        {
            var calculator = new Calculator(10, 0, "/");
            var result = calculator.Calculate();
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine();

        Console.WriteLine("Attempting to use invalid operation:");
        try
        {
            var calculator = new Calculator(10, 5, "%");
            var result = calculator.Calculate();
            Console.WriteLine($"Result: {result}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine();

        Console.WriteLine("Operations with negative numbers:");
        DemonstrateOperation(-10, 5, "+");
        DemonstrateOperation(-10, -5, "*");
        DemonstrateOperation(-10, 2, "/");

        Console.WriteLine();

        Console.WriteLine("Operations with decimal numbers:");
        DemonstrateOperation(10.5, 2.5, "+");
        DemonstrateOperation(10.5, 2.5, "*");
        DemonstrateOperation(10.5, 2.5, "/");

        Console.WriteLine();

        Console.WriteLine("Operations with zero:");
        DemonstrateOperation(0, 5, "+");
        DemonstrateOperation(5, 0, "-");
        DemonstrateOperation(0, 5, "*");
        DemonstrateOperation(0, 5, "/");
    }

    private static void DemonstrateOperation(double a, double b, string operation)
    {
        try
        {
            var calculator = new Calculator(a, b, operation);
            var result = calculator.Calculate();
            Console.WriteLine($"{a} {operation} {b} = {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{a} {operation} {b} => Error: {ex.Message}");
        }
    }
}
