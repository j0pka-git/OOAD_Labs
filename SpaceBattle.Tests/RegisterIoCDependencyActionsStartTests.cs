using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyActionsStartTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveActionsStart_ReturnsCommand()
    {
        var mockObj = new Mock<IMovingObject>();

        new RegisterIoCDependencyActionsStart().Execute();

        var command = Ioc.Resolve<ICommand>("Actions.Start", "Move", mockObj.Object);

        Assert.NotNull(command);
    }

    [Fact]
    public void Execute_StartCommand_PerTickCommandIsInQueueAndIndex()
    {
        var mockObj = new Mock<IMovingObject>();
        var perTickCommand = new Mock<ICommand>();

        new RegisterIoCDependencyActionsStart().Execute();
        Ioc.Register("Commands.Move", args => perTickCommand.Object);

        var startCommand = Ioc.Resolve<ICommand>("Actions.Start", "Move", mockObj.Object);
        startCommand.Execute();

        var receiver = Ioc.Resolve<CommandQueueReceiver>("Receiver.Queue");
        Assert.True(receiver.Contains(perTickCommand.Object));

        var index = Ioc.Resolve<Dictionary<(object obj, string op), ICommand>>("Queue.Index");
        Assert.True(index.ContainsKey((mockObj.Object, "Move")));
        Assert.Same(perTickCommand.Object, index[(mockObj.Object, "Move")]);

        perTickCommand.VerifyNoOtherCalls();
    }
}