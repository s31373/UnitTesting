using GeometricShapes.Shapes;

namespace GeometricShapes.Tests;

public class CylinderTests
{
    [Test]
    public void TestCylinderCalculateArea_ValidDimensions()
    {
        IShape cylinder = new Cylinder(3, 7);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.495).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume_ValidDimensions()
    {
        IShape cylinder = new Cylinder(3, 7);
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateArea_SmallDimensions()
    {
        IShape cylinder = new Cylinder(1, 1);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(12.566).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume_SmallDimensions()
    {
        IShape cylinder = new Cylinder(1, 1);
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(3.142).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateArea_LargeRadius()
    {
        IShape cylinder = new Cylinder(10, 5);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(942.478).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume_LargeRadius()
    {
        IShape cylinder = new Cylinder(10, 5);
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(1570.796).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateArea_LargeHeight()
    {
        IShape cylinder = new Cylinder(2, 20);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(276.460).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume_LargeHeight()
    {
        IShape cylinder = new Cylinder(2, 20);
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(251.327).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateArea_DecimalValues()
    {
        IShape cylinder = new Cylinder(1.5, 4.5);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(56.549).Within(0.001));
    }

    [Test]
    public void TestCylinderCalculateVolume_DecimalValues()
    {
        IShape cylinder = new Cylinder(1.5, 4.5);
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(31.809).Within(0.001));
    }

    [Test]
    public void TestCylinder_ZeroRadius_ReturnsZero()
    {
        IShape cylinder = new Cylinder(0, 5);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(0));
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(0));
    }

    [Test]
    public void TestCylinder_ZeroHeight_ReturnsZeroVolume()
    {
        IShape cylinder = new Cylinder(3, 0);
        Assert.That(cylinder.CalculateArea(), Is.EqualTo(56.549).Within(0.001));
        Assert.That(cylinder.CalculateVolume(), Is.EqualTo(0));
    }
}
