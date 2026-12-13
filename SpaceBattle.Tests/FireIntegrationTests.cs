using Moq;

namespace SpaceBattle.Tests;

public class FireIntegrationTests : IoCTestBase
{
    [Fact]
    public void AuthorizedFire_ThenGameTick_TorpedoAddedToRepositoryAndMoves()
    {
        new RegisterIoCDependencyFireCommand().Execute();

        var ship = new object();
        var shipPosition = new Vector(0, 0);
        var movingAdapter = new Mock<IMovingObject>();
        movingAdapter.SetupGet(a => a.Position).Returns(shipPosition);
        var rotatingAdapter = new Mock<IRotatingObject>();
        rotatingAdapter.SetupGet(a => a.Direction).Returns(new Angle(0));
        Ioc.Register("Adapters.IMovingObject", _ => movingAdapter.Object);
        Ioc.Register("Adapters.IRotatingObject", _ => rotatingAdapter.Object);
        var auth = new Mock<IAuthorization>();
        auth.Setup(a => a.CanFire("p1", "ship1")).Returns(true);

        var fire = Ioc.Resolve<ICommand>("Commands.Fire", ship);
        new AuthorizedFireCommand(auth.Object, "p1", "ship1", fire).Execute();

        var repository = Ioc.Resolve<IGameObjectRepository>("GameObjectRepository");
        Assert.Single(repository.Objects);
        var torpedo = (IMovingObject)repository.Objects.First();
        var expectedPosition = shipPosition + torpedo.Velocity;

        var queue = new CommandQueueReceiver();
        queue.Receive(new MoveCommand(torpedo));
        new Game(repository, queue).Tick();

        Assert.Equal(expectedPosition, torpedo.Position);
    }
}
