using Moq;

namespace SpaceBattle.Tests;

public class RotateCommandTests
{
    [Fact]
    public void Execute_Direction45_AngularVelocity45_DirectionBecomes90()
    {
        var rotatingObject = new Mock<IRotatingObject>();
        rotatingObject.SetupGet(o => o.Direction).Returns(new Angle(1));
        rotatingObject.SetupGet(o => o.AngularVelocity).Returns(new Angle(1));
        var command = new RotateCommand(rotatingObject.Object);

        command.Execute();

        rotatingObject.VerifySet(o => o.Direction = new Angle(2), Times.Once);
    }

    [Fact]
    public void Execute_DirectionGetterThrows_ThrowsException()
    {
        var rotatingObject = new Mock<IRotatingObject>();
        rotatingObject.SetupGet(o => o.Direction).Throws<Exception>();
        rotatingObject.SetupGet(o => o.AngularVelocity).Returns(new Angle(1));
        var command = new RotateCommand(rotatingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }

    [Fact]
    public void Execute_AngularVelocityGetterThrows_ThrowsException()
    {
        var rotatingObject = new Mock<IRotatingObject>();
        rotatingObject.SetupGet(o => o.Direction).Returns(new Angle(1));
        rotatingObject.SetupGet(o => o.AngularVelocity).Throws<Exception>();
        var command = new RotateCommand(rotatingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }

    [Fact]
    public void Execute_DirectionSetterThrows_ThrowsException()
    {
        var rotatingObject = new Mock<IRotatingObject>();
        rotatingObject.SetupGet(o => o.Direction).Returns(new Angle(1));
        rotatingObject.SetupGet(o => o.AngularVelocity).Returns(new Angle(1));
        rotatingObject.SetupSet(o => o.Direction = It.IsAny<Angle>()).Throws<Exception>();
        var command = new RotateCommand(rotatingObject.Object);

        Assert.Throws<Exception>(() => command.Execute());
    }
}
