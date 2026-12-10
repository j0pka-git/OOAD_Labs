using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyRotateCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandsRotate_ReturnsRotateCommand()
    {
        var mockObj = new object();
        var rotatingObject = new Mock<IRotatingObject>();
        object? receivedObj = null;
        Ioc.Register("Adapters.IRotatingObject", args =>
        {
            receivedObj = args[0];
            return rotatingObject.Object;
        });

        new RegisterIoCDependencyRotateCommand().Execute();

        var command = Ioc.Resolve<ICommand>("Commands.Rotate", mockObj);

        Assert.IsType<RotateCommand>(command);
        Assert.Same(mockObj, receivedObj);
    }
}
