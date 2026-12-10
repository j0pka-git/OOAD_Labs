namespace SpaceBattle.Tests;

public class VectorTests
{
    [Fact]
    public void Add_OppositeVectors_ReturnsZeroVector()
    {
        var a = new Vector(1, -1, 2);
        var b = new Vector(-1, 1, -2);

        var sum = a + b;

        Assert.Equal(new Vector(0, 0, 0), sum);
    }

    [Fact]
    public void Add_LeftHasMoreDimensions_ThrowsArgumentException()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(1, 2);

        Assert.Throws<ArgumentException>(() => a + b);
    }

    [Fact]
    public void Add_RightHasMoreDimensions_ThrowsArgumentException()
    {
        var a = new Vector(1, 2);
        var b = new Vector(1, 2, 3);

        Assert.Throws<ArgumentException>(() => a + b);
    }

    [Fact]
    public void Equals_SameCoordinatesDifferentObjects_ReturnsTrue()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(1, 2, 3);

        Assert.True(a.Equals(b));
    }

    [Fact]
    public void EqualityOperator_SameCoordinates_ReturnsTrue()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(1, 2, 3);

        Assert.True(a == b);
    }

    [Fact]
    public void Equals_DifferentCoordinates_ReturnsFalse()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(3, 2, 1);

        Assert.False(a.Equals(b));
    }

    [Fact]
    public void InequalityOperator_DifferentCoordinates_ReturnsTrue()
    {
        var a = new Vector(1, 2, 3);
        var b = new Vector(3, 2, 1);

        Assert.True(a != b);
    }

    [Fact]
    public void GetHashCode_EqualVectors_ReturnsSameHash()
    {
        var a = new Vector(1, -1, 2);
        var b = new Vector(1, -1, 2);

        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }
}
