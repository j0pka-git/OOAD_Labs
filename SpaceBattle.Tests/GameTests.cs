using Moq;

namespace SpaceBattle.Tests;

public class GameTests
{
    [Fact]
    public void Tick_TwoCommandsInQueue_BothExecutedOnce()
    {
        var repo = new Mock<IGameObjectRepository>();
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();
        var queue = new Mock<ICommandQueue>();
        queue.SetupGet(q => q.Commands).Returns(new[] { first.Object, second.Object });
        var game = new Game(repo.Object, queue.Object);

        game.Tick();

        first.Verify(c => c.Execute(), Times.Once);
        second.Verify(c => c.Execute(), Times.Once);
    }

    [Fact]
    public void Tick_FirstCommandThrows_ExceptionPropagatedAndSecondNotExecuted()
    {
        var repo = new Mock<IGameObjectRepository>();
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();
        first.Setup(c => c.Execute()).Throws<InvalidOperationException>();
        var queue = new Mock<ICommandQueue>();
        queue.SetupGet(q => q.Commands).Returns(new[] { first.Object, second.Object });
        var game = new Game(repo.Object, queue.Object);

        Assert.Throws<InvalidOperationException>(() => game.Tick());

        first.Verify(c => c.Execute(), Times.Once);
        second.Verify(c => c.Execute(), Times.Never);
    }

    [Fact]
    public void Tick_EmptyQueue_DoesNothing()
    {
        var repo = new Mock<IGameObjectRepository>();
        var queue = new Mock<ICommandQueue>();
        queue.SetupGet(q => q.Commands).Returns(Array.Empty<ICommand>());
        var game = new Game(repo.Object, queue.Object);

        var exception = Record.Exception(() => game.Tick());

        Assert.Null(exception);
        repo.VerifyNoOtherCalls();
    }

    [Fact]
    public void Commands_ReflectsReceiveAndRemove()
    {
        var receiver = new CommandQueueReceiver();
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();

        receiver.Receive(first.Object);
        receiver.Receive(second.Object);

        Assert.Equal(2, receiver.Commands.Count);
        Assert.Contains(first.Object, receiver.Commands);
        Assert.Contains(second.Object, receiver.Commands);

        receiver.Remove(first.Object);

        Assert.DoesNotContain(first.Object, receiver.Commands);
        Assert.Contains(second.Object, receiver.Commands);
    }
}
