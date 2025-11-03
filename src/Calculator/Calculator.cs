namespace Calculator;

public class Calculator
{
    private readonly double _variableA;
    private readonly double _variableB;
    private readonly string _operation;

    public Calculator(double variableA, double variableB, string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            throw new ArgumentException("Operation cannot be null or empty", nameof(operation));
        }

        if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
        {
            throw new ArgumentException(
                $"Invalid operation: {operation}. Valid operations are: +, -, *, /",
                nameof(operation));
        }

        _variableA = variableA;
        _variableB = variableB;
        _operation = operation;
    }

    public double Calculate()
    {
        return _operation switch
        {
            "+" => _variableA + _variableB,
            "-" => _variableA - _variableB,
            "*" => _variableA * _variableB,
            "/" => DivideWithZeroCheck(_variableA, _variableB),
            _ => throw new InvalidOperationException($"Unsupported operation: {_operation}")
        };
    }

    private double DivideWithZeroCheck(double numerator, double denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero");
        }
        return numerator / denominator;
    }

    public double VariableA => _variableA;

    public double VariableB => _variableB;

    public string Operation => _operation;
}
