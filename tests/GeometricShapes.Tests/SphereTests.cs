using GeometricShapes.Shapes;

namespace GeometricShapes.Tests;

public class SphereTests
{
    [Test]
    public void TestSphereCalculateArea_ValidRadius()
    {
        IShape sphere = new Sphere(5);
        Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateVolume_ValidRadius()
    {
        IShape sphere = new Sphere(5);
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateArea_SmallRadius()
    {
        IShape sphere = new Sphere(1);
        Assert.That(sphere.CalculateArea(), Is.EqualTo(12.566).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateVolume_SmallRadius()
    {
        IShape sphere = new Sphere(1);
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(4.189).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateArea_LargeRadius()
    {
        IShape sphere = new Sphere(100);
        Assert.That(sphere.CalculateArea(), Is.EqualTo(125663.706).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateVolume_LargeRadius()
    {
        IShape sphere = new Sphere(100);
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(4188790.205).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateArea_DecimalRadius()
    {
        IShape sphere = new Sphere(2.5);
        Assert.That(sphere.CalculateArea(), Is.EqualTo(78.540).Within(0.001));
    }

    [Test]
    public void TestSphereCalculateVolume_DecimalRadius()
    {
        IShape sphere = new Sphere(2.5);
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(65.450).Within(0.001));
    }

    [Test]
    public void TestSphere_ZeroRadius_ReturnsZero()
    {
        IShape sphere = new Sphere(0);
        Assert.That(sphere.CalculateArea(), Is.EqualTo(0));
        Assert.That(sphere.CalculateVolume(), Is.EqualTo(0));
    }
}
