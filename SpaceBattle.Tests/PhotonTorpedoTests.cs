namespace SpaceBattle.Tests;

public class PhotonTorpedoTests
{
    [Fact]
    public void Constructor_KeepsPosition()
    {
        var position = new Vector(12, 5);

        var torpedo = new PhotonTorpedo(position, new Angle(0), 5);

        Assert.Equal(position, torpedo.Position);
    }

    [Fact]
    public void Velocity_Direction0_Speed5_Returns5_0()
    {
        var torpedo = new PhotonTorpedo(new Vector(0, 0), new Angle(0), 5);

        Assert.Equal(new Vector(5, 0), torpedo.Velocity);
    }

    [Fact]
    public void Velocity_Direction2_Speed5_Returns0_5()
    {
        var torpedo = new PhotonTorpedo(new Vector(0, 0), new Angle(2), 5);

        Assert.Equal(new Vector(0, 5), torpedo.Velocity);
    }

    [Fact]
    public void MoveCommand_Execute_ShiftsPositionByVelocity()
    {
        var torpedo = new PhotonTorpedo(new Vector(12, 5), new Angle(2), 5);
        var command = new MoveCommand(torpedo);

        command.Execute();

        Assert.Equal(new Vector(12, 10), torpedo.Position);
    }

    [Fact]
    public void Torpedo_IsAssignableToIMovingObject()
    {
        var torpedo = new PhotonTorpedo(new Vector(0, 0), new Angle(0), 5);

        IMovingObject movingObject = torpedo;

        Assert.Same(torpedo, movingObject);
    }
}
