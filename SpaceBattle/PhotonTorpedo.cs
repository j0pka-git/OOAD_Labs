namespace SpaceBattle;

public sealed class PhotonTorpedo : IMovingObject
{
    private readonly Angle _direction;
    private readonly int _speed;

    public PhotonTorpedo(Vector position, Angle direction, int speed)
    {
        Position = position;
        _direction = direction;
        _speed = speed;
    }

    public Vector Position { get; set; }

    public Vector Velocity => new(
        (int)Math.Round(_speed * Math.Cos(_direction)),
        (int)Math.Round(_speed * Math.Sin(_direction)));
}
