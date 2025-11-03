using GeometricShapes.Shapes;

namespace GeometricShapes.Tests;

public class RectangleTests
{
    [Test]
    public void TestRectangleCalculateArea_ValidDimensions()
    {
        IShape rectangle = new Rectangle(4, 8);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(32));
    }

    [Test]
    public void TestRectangleCalculateVolume_Returns0()
    {
        IShape rectangle = new Rectangle(4, 8);
        Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0));
    }

    [Test]
    public void TestRectangleCalculateArea_Square()
    {
        IShape rectangle = new Rectangle(5, 5);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(25));
    }

    [Test]
    public void TestRectangleCalculateArea_SmallDimensions()
    {
        IShape rectangle = new Rectangle(1, 2);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(2));
    }

    [Test]
    public void TestRectangleCalculateArea_LargeDimensions()
    {
        IShape rectangle = new Rectangle(100, 50);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(5000));
    }

    [Test]
    public void TestRectangleCalculateArea_DecimalValues()
    {
        IShape rectangle = new Rectangle(3.5, 2.5);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(8.75));
    }

    [Test]
    public void TestRectangleCalculateArea_VerySmallDimensions()
    {
        IShape rectangle = new Rectangle(0.1, 0.2);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(0.02).Within(0.001));
    }

    [Test]
    public void TestRectangle_ZeroLength_ReturnsZero()
    {
        IShape rectangle = new Rectangle(0, 5);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(0));
    }

    [Test]
    public void TestRectangle_ZeroWidth_ReturnsZero()
    {
        IShape rectangle = new Rectangle(5, 0);
        Assert.That(rectangle.CalculateArea(), Is.EqualTo(0));
    }
}
