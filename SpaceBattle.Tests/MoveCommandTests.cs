using Moq;

namespace SpaceBattle.Tests;

public class MoveCommandTests
{
    [Fact]
    public void Execute_Position12_5_VelocityMinus4_1_PositionBecomes8_6()
    {
        var movingObject = new Mock<IMovingObject>();
        movingObject.SetupGet(o => o.Position).Returns(new Vector(12, 5));
        movingObject.SetupGet(o => o.Velocity).Returns(new Vector(-4, 1));
        var command = new MoveCommand(movingObject.Object);

        command.Execute();

        movingObject.VerifySet(o => o.Position = new Vector(8, 6), Times.Once);
    }

    [Fact]
    public void Execute_PositionGetterThrows_ThrowsException()
    {
        var movingObject = new Mock<IMovingObject>();
        movingObject.SetupGet(o => o.Position).Throws<Exception>();
        movingObject.SetupGet(o => o.Velocity).Returns(new Vector(-4, 1));
        var command = new MoveCommand(movingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }

    [Fact]
    public void Execute_VelocityGetterThrows_ThrowsException()
    {
        var movingObject = new Mock<IMovingObject>();
        movingObject.SetupGet(o => o.Position).Returns(new Vector(12, 5));
        movingObject.SetupGet(o => o.Velocity).Throws<Exception>();
        var command = new MoveCommand(movingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }

    [Fact]
    public void Execute_PositionSetterThrows_ThrowsException()
    {
        var movingObject = new Mock<IMovingObject>();
        movingObject.SetupGet(o => o.Position).Returns(new Vector(12, 5));
        movingObject.SetupGet(o => o.Velocity).Returns(new Vector(-4, 1));
        movingObject.SetupSet(o => o.Position = It.IsAny<Vector>()).Throws<Exception>();
        var command = new MoveCommand(movingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }
}