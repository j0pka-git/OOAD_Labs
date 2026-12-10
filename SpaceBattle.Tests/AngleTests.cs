namespace SpaceBattle.Tests;

public class AngleTests
{
    [Fact]
    public void Add_NumeratorsOverflowDenominator_ReturnsSumModuloDenominator()
    {
        var sum = new Angle(5) + new Angle(7);

        Assert.True(sum == new Angle(4));
    }

    [Fact]
    public void Equals_NumeratorsCongruentModuloDenominator_ReturnsTrue()
    {
        Assert.True(new Angle(15).Equals(new Angle(23)));
    }

    [Fact]
    public void EqualityOperator_NumeratorsCongruentModuloDenominator_ReturnsTrue()
    {
        Assert.True(new Angle(15) == new Angle(23));
    }

    [Fact]
    public void Equals_DifferentNormalizedNumerators_ReturnsFalse()
    {
        Assert.False(new Angle(1).Equals(new Angle(2)));
    }

    [Fact]
    public void InequalityOperator_DifferentNormalizedNumerators_ReturnsTrue()
    {
        Assert.True(new Angle(1) != new Angle(2));
    }

    [Fact]
    public void GetHashCode_EqualAngles_ReturnsSameHash()
    {
        Assert.Equal(new Angle(15).GetHashCode(), new Angle(23).GetHashCode());
    }

    [Fact]
    public void ImplicitDouble_ZeroAngle_CosIsOne()
    {
        Assert.Equal(1.0, Math.Cos(new Angle(0)));
    }

    [Fact]
    public void ImplicitDouble_QuarterTurnAngle_SinIsOne()
    {
        Assert.True(Math.Abs(Math.Sin(new Angle(2)) - 1.0) < 1e-9);
    }
}