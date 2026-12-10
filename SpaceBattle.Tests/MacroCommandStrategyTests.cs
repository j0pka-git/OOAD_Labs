using Moq;

namespace SpaceBattle.Tests;

public class MacroCommandStrategyTests : IoCTestBase
{
    [Fact]
    public void Resolve_SpecsAndCommandsRegistered_ReturnsMacroCommandExecutingAllCommands()
    {
        var firstCommand = new Mock<ICommand>();
        var secondCommand = new Mock<ICommand>();
        Ioc.Register("Specs.Test", _ => new[] { "Commands.CmdA", "Commands.CmdB" });
        Ioc.Register("Commands.CmdA", _ => firstCommand.Object);
        Ioc.Register("Commands.CmdB", _ => secondCommand.Object);
        Ioc.Register("Macro.Test", new ResolveMacroCommandStrategy("Test").Resolve);

        var command = Ioc.Resolve<ICommand>("Macro.Test");

        Assert.IsType<MacroCommand>(command);
        command.Execute();
        firstCommand.Verify(c => c.Execute(), Times.Once);
        secondCommand.Verify(c => c.Execute(), Times.Once);
    }

    [Fact]
    public void Resolve_SpecsNotRegistered_Throws()
    {
        Ioc.Register("Macro.Test", new ResolveMacroCommandStrategy("Test").Resolve);

        Assert.Throws<InvalidOperationException>(() => Ioc.Resolve<ICommand>("Macro.Test"));
    }

    [Fact]
    public void Resolve_OneCommandNotRegistered_Throws()
    {
        var firstCommand = new Mock<ICommand>();
        Ioc.Register("Specs.Test", _ => new[] { "Commands.CmdA", "Commands.CmdB" });
        Ioc.Register("Commands.CmdA", _ => firstCommand.Object);
        Ioc.Register("Macro.Test", new ResolveMacroCommandStrategy("Test").Resolve);

        Assert.Throws<InvalidOperationException>(() => Ioc.Resolve<ICommand>("Macro.Test"));
    }
}
