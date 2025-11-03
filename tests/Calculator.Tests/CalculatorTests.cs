namespace Calculator.Tests;

[TestFixture]
public class CalculatorTests
{
    [Test]
    public void Addition_WithPositiveNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(10, 5, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(15));
    }

    [Test]
    public void Addition_WithNegativeNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(-10, -5, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-15));
    }

    [Test]
    public void Addition_WithMixedSignNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(-10, 5, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Addition_WithZero_ReturnsOtherNumber()
    {
        var calculator = new Calculator(10, 0, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Addition_WithDecimalNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(10.5, 5.25, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(15.75).Within(0.0001));
    }

    [Test]
    public void Addition_WithLargeNumbers_ReturnsCorrectSum()
    {
        var calculator = new Calculator(1000000, 2000000, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(3000000));
    }

    [Test]
    public void Subtraction_WithPositiveNumbers_ReturnsCorrectDifference()
    {
        var calculator = new Calculator(10, 5, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void Subtraction_WithNegativeNumbers_ReturnsCorrectDifference()
    {
        var calculator = new Calculator(-10, -5, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Subtraction_ResultingInNegative_ReturnsCorrectDifference()
    {
        var calculator = new Calculator(5, 10, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Subtraction_WithZero_ReturnsCorrectResult()
    {
        var calculator = new Calculator(10, 0, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Subtraction_FromZero_ReturnsNegativeNumber()
    {
        var calculator = new Calculator(0, 5, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-5));
    }

    [Test]
    public void Subtraction_WithDecimalNumbers_ReturnsCorrectDifference()
    {
        var calculator = new Calculator(10.5, 5.25, "-");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(5.25).Within(0.0001));
    }

    [Test]
    public void Multiplication_WithPositiveNumbers_ReturnsCorrectProduct()
    {
        var calculator = new Calculator(10, 5, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void Multiplication_WithNegativeNumbers_ReturnsPositiveProduct()
    {
        var calculator = new Calculator(-10, -5, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(50));
    }

    [Test]
    public void Multiplication_WithMixedSignNumbers_ReturnsNegativeProduct()
    {
        var calculator = new Calculator(-10, 5, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-50));
    }

    [Test]
    public void Multiplication_WithZero_ReturnsZero()
    {
        var calculator = new Calculator(10, 0, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Multiplication_WithDecimalNumbers_ReturnsCorrectProduct()
    {
        var calculator = new Calculator(10.5, 2.0, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(21.0).Within(0.0001));
    }

    [Test]
    public void Multiplication_WithOne_ReturnsOriginalNumber()
    {
        var calculator = new Calculator(10, 1, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Multiplication_WithLargeNumbers_ReturnsCorrectProduct()
    {
        var calculator = new Calculator(1000, 2000, "*");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(2000000));
    }

    [Test]
    public void Division_WithPositiveNumbers_ReturnsCorrectQuotient()
    {
        var calculator = new Calculator(10, 5, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void Division_WithNegativeNumbers_ReturnsPositiveQuotient()
    {
        var calculator = new Calculator(-10, -5, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public void Division_WithMixedSignNumbers_ReturnsNegativeQuotient()
    {
        var calculator = new Calculator(-10, 5, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(-2));
    }

    [Test]
    public void Division_ResultingInDecimal_ReturnsCorrectQuotient()
    {
        var calculator = new Calculator(10, 3, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(3.333333).Within(0.0001));
    }

    [Test]
    public void Division_WithDecimalNumbers_ReturnsCorrectQuotient()
    {
        var calculator = new Calculator(10.5, 2.5, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(4.2).Within(0.0001));
    }

    [Test]
    public void Division_ByOne_ReturnsOriginalNumber()
    {
        var calculator = new Calculator(10, 1, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(10));
    }

    [Test]
    public void Division_ZeroByNumber_ReturnsZero()
    {
        var calculator = new Calculator(0, 5, "/");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void Division_ByZero_ThrowsDivideByZeroException()
    {
        var calculator = new Calculator(10, 0, "/");
        Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
    }

    [Test]
    public void Division_ByZeroWithMessage_ContainsCorrectMessage()
    {
        var calculator = new Calculator(10, 0, "/");
        var ex = Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
        Assert.That(ex.Message, Does.Contain("Cannot divide by zero"));
    }

    [Test]
    public void Constructor_WithValidParameters_CreatesCalculator()
    {
        var calculator = new Calculator(10, 5, "+");
        Assert.That(calculator.VariableA, Is.EqualTo(10));
        Assert.That(calculator.VariableB, Is.EqualTo(5));
        Assert.That(calculator.Operation, Is.EqualTo("+"));
    }

    [Test]
    public void Constructor_WithInvalidOperation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Calculator(10, 5, "%"));
    }

    [Test]
    public void Constructor_WithEmptyOperation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Calculator(10, 5, ""));
    }

    [Test]
    public void Constructor_WithNullOperation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Calculator(10, 5, null!));
    }

    [Test]
    public void Constructor_WithWhitespaceOperation_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Calculator(10, 5, "   "));
    }

    [Test]
    public void Constructor_WithInvalidOperationMessage_ContainsValidOperations()
    {
        var ex = Assert.Throws<ArgumentException>(() => new Calculator(10, 5, "%"));
        Assert.That(ex.Message, Does.Contain("+"));
        Assert.That(ex.Message, Does.Contain("-"));
        Assert.That(ex.Message, Does.Contain("*"));
        Assert.That(ex.Message, Does.Contain("/"));
    }

    [Test]
    public void VariableA_ReturnsCorrectValue()
    {
        var calculator = new Calculator(42.5, 10, "+");
        var value = calculator.VariableA;
        Assert.That(value, Is.EqualTo(42.5));
    }

    [Test]
    public void VariableB_ReturnsCorrectValue()
    {
        var calculator = new Calculator(10, 33.7, "+");
        var value = calculator.VariableB;
        Assert.That(value, Is.EqualTo(33.7));
    }

    [Test]
    public void Operation_ReturnsCorrectValue()
    {
        var calculator = new Calculator(10, 5, "*");
        var operation = calculator.Operation;
        Assert.That(operation, Is.EqualTo("*"));
    }

    [Test]
    public void Calculate_WithVerySmallNumbers_ReturnsCorrectResult()
    {
        var calculator = new Calculator(0.0001, 0.0002, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(0.0003).Within(0.00001));
    }

    [Test]
    public void Calculate_WithVeryLargeNumbers_ReturnsCorrectResult()
    {
        var calculator = new Calculator(1e10, 2e10, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(3e10).Within(1e5));
    }

    [Test]
    public void Calculate_WithMaxDoubleValue_HandlesCorrectly()
    {
        var calculator = new Calculator(double.MaxValue, 0, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(double.MaxValue));
    }

    [Test]
    public void Calculate_WithMinDoubleValue_HandlesCorrectly()
    {
        var calculator = new Calculator(double.MinValue, 0, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(double.MinValue));
    }

    [Test]
    public void Calculate_WithNegativeZero_HandlesCorrectly()
    {
        var calculator = new Calculator(-0.0, 5, "+");
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    [TestCase(10, 5, "+", 15)]
    [TestCase(10, 5, "-", 5)]
    [TestCase(10, 5, "*", 50)]
    [TestCase(10, 5, "/", 2)]
    [TestCase(0, 0, "+", 0)]
    [TestCase(0, 0, "-", 0)]
    [TestCase(0, 0, "*", 0)]
    [TestCase(-5, -5, "+", -10)]
    [TestCase(-5, -5, "-", 0)]
    [TestCase(-5, -5, "*", 25)]
    [TestCase(-5, -5, "/", 1)]
    [TestCase(100, 4, "/", 25)]
    [TestCase(7, 2, "-", 5)]
    public void Calculate_WithVariousInputs_ReturnsExpectedResult(
        double a, double b, string operation, double expected)
    {
        var calculator = new Calculator(a, b, operation);
        var result = calculator.Calculate();
        Assert.That(result, Is.EqualTo(expected).Within(0.0001));
    }
}
