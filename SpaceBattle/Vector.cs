namespace SpaceBattle;

public sealed class Vector : IEquatable<Vector>
{
    private readonly int[] _coordinates;

    public Vector(params int[] coordinates)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        _coordinates = (int[])coordinates.Clone();
    }

    public int Dimension => _coordinates.Length;

    public int this[int index] => _coordinates[index];

    public static Vector operator +(Vector left, Vector right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Dimension != right.Dimension)
        {
            throw new ArgumentException(
                $"Размерности векторов не совпадают: {left.Dimension} и {right.Dimension}.");
        }

        var sum = new int[left.Dimension];
        for (var i = 0; i < sum.Length; i++)
        {
            sum[i] = left._coordinates[i] + right._coordinates[i];
        }

        return new Vector(sum);
    }

    public bool Equals(Vector? other) =>
        other is not null && _coordinates.AsSpan().SequenceEqual(other._coordinates);

    public override bool Equals(object? obj) => Equals(obj as Vector);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var coordinate in _coordinates)
        {
            hash.Add(coordinate);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(Vector? left, Vector? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Vector? left, Vector? right) => !(left == right);
}
