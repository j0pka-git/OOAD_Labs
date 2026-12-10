namespace SpaceBattle;

public interface IRotatingObject
{
    Angle Direction { get; set; }

    Angle AngularVelocity { get; }
}
