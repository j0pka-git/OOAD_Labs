using Moq;

namespace SpaceBattle.Tests;

public class CommandInjectableCommandTests
{
    [Fact]
    public void Execute_InjectedCommandExecutedExactlyOnce()
    {
        var command = new Mock<ICommand>();
        var injectable = new CommandInjectableCommand();
        injectable.Inject(command.Object);

        injectable.Execute();

        command.Verify(c => c.Execute(), Times.Once);
        command.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_WithoutInjection_ThrowsInvalidOperationException()
    {
        var injectable = new CommandInjectableCommand();

        Assert.Throws<InvalidOperationException>(() => injectable.Execute());
    }

    [Fact]
    public void Execute_RepeatedInjection_LastInjectedCommandExecuted()
    {
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();
        var injectable = new CommandInjectableCommand();
        injectable.Inject(first.Object);
        injectable.Inject(second.Object);

        injectable.Execute();

        second.Verify(c => c.Execute(), Times.Once);
        first.Verify(c => c.Execute(), Times.Never);
    }
}
