using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyActionsStopTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveActionsStop_ReturnsCommand()
    {
        var mockObj = new Mock<IMovingObject>();

        new RegisterIoCDependencyActionsStop().Execute();

        var command = Ioc.Resolve<ICommand>("Actions.Stop", "Move", mockObj.Object);

        Assert.NotNull(command);
    }

    [Fact]
    public void Execute_StopCommand_PerTickCommandIsRemovedFromQueueAndIndex()
    {
        var mockObj = new Mock<IMovingObject>();
        var perTickCommand = new Mock<ICommand>();

        Ioc.Register("Commands.Move", args => perTickCommand.Object);
        new RegisterIoCDependencyActionsStart().Execute();
        new RegisterIoCDependencyActionsStop().Execute();

        var startCommand = Ioc.Resolve<ICommand>("Actions.Start", "Move", mockObj.Object);
        startCommand.Execute();

        var queue = Ioc.Resolve<ICommandQueue>("Receiver.Queue");
        Assert.True(queue.Contains(perTickCommand.Object));

        var stopCommand = Ioc.Resolve<ICommand>("Actions.Stop", "Move", mockObj.Object);
        stopCommand.Execute();

        Assert.False(queue.Contains(perTickCommand.Object));

        var index = Ioc.Resolve<IDictionary<(object obj, string op), ICommand>>("Queue.Index");
        Assert.Empty(index);

        perTickCommand.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_StopWithoutStart_DoesNotThrow()
    {
        var mockObj = new Mock<IMovingObject>();

        new RegisterIoCDependencyActionsStart().Execute();
        new RegisterIoCDependencyActionsStop().Execute();

        var stopCommand = Ioc.Resolve<ICommand>("Actions.Stop", "Move", mockObj.Object);

        var exception = Record.Exception(() => stopCommand.Execute());

        Assert.Null(exception);
    }
}
