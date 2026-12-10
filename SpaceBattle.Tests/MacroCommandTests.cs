using Moq;

namespace SpaceBattle.Tests;

public class MacroCommandTests
{
    [Fact]
    public void Execute_ThreeCommands_AllExecutedInOrder()
    {
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();
        var third = new Mock<ICommand>();
        var sequence = new MockSequence();
        first.InSequence(sequence).Setup(c => c.Execute());
        second.InSequence(sequence).Setup(c => c.Execute());
        third.InSequence(sequence).Setup(c => c.Execute());
        var macroCommand = new MacroCommand(new[] { first.Object, second.Object, third.Object });

        macroCommand.Execute();

        first.Verify(c => c.Execute(), Times.Once);
        second.Verify(c => c.Execute(), Times.Once);
        third.Verify(c => c.Execute(), Times.Once);
    }

    [Fact]
    public void Execute_SecondCommandThrows_ThrowsAndThirdNotExecuted()
    {
        var first = new Mock<ICommand>();
        var second = new Mock<ICommand>();
        var third = new Mock<ICommand>();
        second.Setup(c => c.Execute()).Throws<InvalidOperationException>();
        var macroCommand = new MacroCommand(new[] { first.Object, second.Object, third.Object });

        Assert.Throws<InvalidOperationException>(() => macroCommand.Execute());

        first.Verify(c => c.Execute(), Times.Once);
        second.Verify(c => c.Execute(), Times.Once);
        third.Verify(c => c.Execute(), Times.Never);
    }
}
