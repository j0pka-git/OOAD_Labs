using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyMoveCommandTests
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
}
