using Moq;

namespace SpaceBattle.Tests;

public class AuthorizedFireCommandTests
{
    [Fact]
    public void Execute_PlayerAuthorized_InnerCommandExecuted()
    {
        var auth = new Mock<IAuthorization>();
        auth.Setup(a => a.CanFire("player-1", "ship-1")).Returns(true);
        var inner = new Mock<ICommand>();
        var command = new AuthorizedFireCommand(auth.Object, "player-1", "ship-1", inner.Object);

        command.Execute();

        inner.Verify(c => c.Execute(), Times.Once);
        inner.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_PlayerNotAuthorized_ThrowsUnauthorizedAccessAndInnerNotExecuted()
    {
        var auth = new Mock<IAuthorization>();
        auth.Setup(a => a.CanFire("player-1", "ship-1")).Returns(false);
        var inner = new Mock<ICommand>();
        var command = new AuthorizedFireCommand(auth.Object, "player-1", "ship-1", inner.Object);

        Assert.Throws<UnauthorizedAccessException>(() => command.Execute());

        inner.Verify(c => c.Execute(), Times.Never);
        inner.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_CanFireThrows_ExceptionPropagatedAndInnerNotExecuted()
    {
        var auth = new Mock<IAuthorization>();
        auth.Setup(a => a.CanFire("player-1", "ship-1")).Throws<InvalidOperationException>();
        var inner = new Mock<ICommand>();
        var command = new AuthorizedFireCommand(auth.Object, "player-1", "ship-1", inner.Object);

        Assert.Throws<InvalidOperationException>(() => command.Execute());

        inner.Verify(c => c.Execute(), Times.Never);
        inner.VerifyNoOtherCalls();
    }
}
