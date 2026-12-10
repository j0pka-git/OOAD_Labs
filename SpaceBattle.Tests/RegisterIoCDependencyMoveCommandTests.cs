using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyMoveCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandsMove_ReturnsMoveCommand()
    {
        var mockObj = new object();
        var movingObject = new Mock<IMovingObject>();
        object? receivedObj = null;
        Ioc.Register("Adapters.IMovingObject", args =>
        {
            receivedObj = args[0];
            return movingObject.Object;
        });

        new RegisterIoCDependencyMoveCommand().Execute();

        var command = Ioc.Resolve<ICommand>("Commands.Move", mockObj);

        Assert.IsType<MoveCommand>(command);
        Assert.Same(mockObj, receivedObj);
    }

    [Fact]
    public void RegistrationInsideScope_IsNotVisibleAfterScopeEnds()
    {
        Ioc.BeginScope();
        Ioc.Register("Scoped.Dependency", _ => new object());
        Assert.NotNull(Ioc.Resolve<object>("Scoped.Dependency"));
        Ioc.EndScope();

        Assert.Throws<InvalidOperationException>(() => Ioc.Resolve<object>("Scoped.Dependency"));
    }
}
