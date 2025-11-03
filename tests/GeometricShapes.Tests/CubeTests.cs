using GeometricShapes.Shapes;

namespace GeometricShapes.Tests;

public class CubeTests
{
    [Test]
    public void TestCubeCalculateArea_ValidSide()
    {
        IShape cube = new Cube(4);
        Assert.That(cube.CalculateArea(), Is.EqualTo(96));
    }

    [Test]
    public void TestCubeCalculateVolume_ValidSide()
    {
        IShape cube = new Cube(4);
        Assert.That(cube.CalculateVolume(), Is.EqualTo(64));
    }

    [Test]
    public void TestCubeCalculateArea_SmallSide()
    {
        IShape cube = new Cube(1);
        Assert.That(cube.CalculateArea(), Is.EqualTo(6));
    }

    [Test]
    public void TestCubeCalculateVolume_SmallSide()
    {
        IShape cube = new Cube(1);
        Assert.That(cube.CalculateVolume(), Is.EqualTo(1));
    }

    [Test]
    public void TestCubeCalculateArea_LargeSide()
    {
        IShape cube = new Cube(10);
        Assert.That(cube.CalculateArea(), Is.EqualTo(600));
    }

    [Test]
    public void TestCubeCalculateVolume_LargeSide()
    {
        IShape cube = new Cube(10);
        Assert.That(cube.CalculateVolume(), Is.EqualTo(1000));
    }

    [Test]
    public void TestCubeCalculateArea_DecimalSide()
    {
        IShape cube = new Cube(2.5);
        Assert.That(cube.CalculateArea(), Is.EqualTo(37.5));
    }

    [Test]
    public void TestCubeCalculateVolume_DecimalSide()
    {
        IShape cube = new Cube(2.5);
        Assert.That(cube.CalculateVolume(), Is.EqualTo(15.625));
    }

    [Test]
    public void TestCubeCalculateArea_VerySmallSide()
    {
        IShape cube = new Cube(0.5);
        Assert.That(cube.CalculateArea(), Is.EqualTo(1.5));
    }

    [Test]
    public void TestCubeCalculateVolume_VerySmallSide()
    {
        IShape cube = new Cube(0.5);
        Assert.That(cube.CalculateVolume(), Is.EqualTo(0.125));
    }

    [Test]
    public void TestCube_ZeroSide_ReturnsZero()
    {
        IShape cube = new Cube(0);
        Assert.That(cube.CalculateArea(), Is.EqualTo(0));
        Assert.That(cube.CalculateVolume(), Is.EqualTo(0));
    }
}
