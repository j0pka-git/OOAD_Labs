using Moq;

namespace SpaceBattle.Tests;

public class FireCommandTests
{
    [Fact]
    public void Execute_AddsTorpedoWithShipPositionAndVelocityAlongDirection()
    {
        var position = new Vector(12, 5);
        var repo = new Mock<IGameObjectRepository>();
        var positionSource = new Mock<IMovingObject>();
        positionSource.SetupGet(s => s.Position).Returns(position);
        var directionSource = new Mock<IRotatingObject>();
        directionSource.SetupGet(s => s.Direction).Returns(new Angle(2));
        var command = new FireCommand(repo.Object, positionSource.Object, directionSource.Object, 5, "torpedo-1");

        command.Execute();

        repo.Verify(r => r.Add("torpedo-1", It.Is<object>(o =>
            o.GetType() == typeof(PhotonTorpedo) &&
            ((PhotonTorpedo)o).Position == position &&
            ((PhotonTorpedo)o).Velocity == new Vector(0, 5))), Times.Once);
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_PositionGetterThrows_ExceptionPropagated()
    {
        var repo = new Mock<IGameObjectRepository>();
        var positionSource = new Mock<IMovingObject>();
        positionSource.SetupGet(s => s.Position).Throws<InvalidOperationException>();
        var directionSource = new Mock<IRotatingObject>();
        var command = new FireCommand(repo.Object, positionSource.Object, directionSource.Object, 5, "torpedo-1");

        Assert.Throws<InvalidOperationException>(() => command.Execute());

        repo.Verify(r => r.Add(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
    }

    [Fact]
    public void Execute_DirectionGetterThrows_ExceptionPropagated()
    {
        var repo = new Mock<IGameObjectRepository>();
        var positionSource = new Mock<IMovingObject>();
        positionSource.SetupGet(s => s.Position).Returns(new Vector(12, 5));
        var directionSource = new Mock<IRotatingObject>();
        directionSource.SetupGet(s => s.Direction).Throws<InvalidOperationException>();
        var command = new FireCommand(repo.Object, positionSource.Object, directionSource.Object, 5, "torpedo-1");

        Assert.Throws<InvalidOperationException>(() => command.Execute());

        repo.Verify(r => r.Add(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
    }

    [Fact]
    public void Execute_RepositoryAddThrows_ExceptionPropagated()
    {
        var repo = new Mock<IGameObjectRepository>();
        repo.Setup(r => r.Add(It.IsAny<string>(), It.IsAny<object>())).Throws<InvalidOperationException>();
        var positionSource = new Mock<IMovingObject>();
        positionSource.SetupGet(s => s.Position).Returns(new Vector(12, 5));
        var directionSource = new Mock<IRotatingObject>();
        directionSource.SetupGet(s => s.Direction).Returns(new Angle(2));
        var command = new FireCommand(repo.Object, positionSource.Object, directionSource.Object, 5, "torpedo-1");

        Assert.Throws<InvalidOperationException>(() => command.Execute());

        repo.Verify(r => r.Add("torpedo-1", It.IsAny<object>()), Times.Once);
    }
}
