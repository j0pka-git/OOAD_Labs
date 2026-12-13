using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyFireCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandsFire_ReturnsFireCommand_AddingTorpedoToRepository()
    {
        var mockObj = new object();
        var position = new Vector(12, 5);
        var movingObject = new Mock<IMovingObject>();
        movingObject.SetupGet(s => s.Position).Returns(position);
        var rotatingObject = new Mock<IRotatingObject>();
        rotatingObject.SetupGet(s => s.Direction).Returns(new Angle(2));
        object? receivedMovingObj = null;
        object? receivedRotatingObj = null;
        Ioc.Register("Adapters.IMovingObject", args =>
        {
            receivedMovingObj = args[0];
            return movingObject.Object;
        });
        Ioc.Register("Adapters.IRotatingObject", args =>
        {
            receivedRotatingObj = args[0];
            return rotatingObject.Object;
        });

        new RegisterIoCDependencyFireCommand().Execute();

        var command = Ioc.Resolve<ICommand>("Commands.Fire", mockObj);

        Assert.IsType<FireCommand>(command);
        Assert.Same(mockObj, receivedMovingObj);
        Assert.Same(mockObj, receivedRotatingObj);

        command.Execute();

        var repository = Ioc.Resolve<IGameObjectRepository>("GameObjectRepository");
        Assert.Single(repository.Objects);
        var torpedo = Assert.IsType<PhotonTorpedo>(repository.Objects.Single());
        Assert.Equal(position, torpedo.Position);
        Assert.Equal(new Vector(0, 5), torpedo.Velocity);
    }

    [Fact]
    public void Execute_RepositoryRegistration_ResolvesSameInstanceWithinScope()
    {
        new RegisterIoCDependencyFireCommand().Execute();

        var first = Ioc.Resolve<IGameObjectRepository>("GameObjectRepository");
        var second = Ioc.Resolve<IGameObjectRepository>("GameObjectRepository");

        Assert.IsType<GameObjectRepository>(first);
        Assert.Same(first, second);
    }
}
