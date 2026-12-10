namespace SpaceBattle;

public sealed class Angle : IEquatable<Angle>
{
    public static readonly int Denominator = 8;

    public Angle(int numerator)
    {
        Numerator = ((numerator % Denominator) + Denominator) % Denominator;
    }

    public int Numerator { get; }

    public static Angle operator +(Angle left, Angle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return new Angle(left.Numerator + right.Numerator);
    }

    public static implicit operator double(Angle angle)
    {
        ArgumentNullException.ThrowIfNull(angle);

        return angle.Numerator * 2 * Math.PI / Denominator;
    }

    public bool Equals(Angle? other) => other is not null && Numerator == other.Numerator;

    public override bool Equals(object? obj) => Equals(obj as Angle);

    public override int GetHashCode() => Numerator.GetHashCode();

    public static bool operator ==(Angle? left, Angle? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Angle? left, Angle? right) => !(left == right);
}