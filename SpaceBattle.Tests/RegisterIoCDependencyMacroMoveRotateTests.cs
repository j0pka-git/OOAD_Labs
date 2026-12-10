using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyMacroMoveRotateTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveMacroMove_ReturnsMacroCommandExecutingMoveCommand()
    {
        var moveCommand = new Mock<ICommand>();
        var rotateCommand = new Mock<ICommand>();
        Ioc.Register("Specs.Move", _ => new[] { "Commands.Move" });
        Ioc.Register("Specs.Rotate", _ => new[] { "Commands.Rotate" });
        Ioc.Register("Commands.Move", _ => moveCommand.Object);
        Ioc.Register("Commands.Rotate", _ => rotateCommand.Object);

        new RegisterIoCDependencyMacroMoveRotate().Execute();

        var command = Ioc.Resolve<ICommand>("Macro.Move");

        Assert.IsType<MacroCommand>(command);
        command.Execute();
        moveCommand.Verify(c => c.Execute(), Times.Once);
    }

    [Fact]
    public void Execute_AfterRegistration_ResolveMacroRotate_ReturnsMacroCommandExecutingRotateCommand()
    {
        var moveCommand = new Mock<ICommand>();
        var rotateCommand = new Mock<ICommand>();
        Ioc.Register("Specs.Move", _ => new[] { "Commands.Move" });
        Ioc.Register("Specs.Rotate", _ => new[] { "Commands.Rotate" });
        Ioc.Register("Commands.Move", _ => moveCommand.Object);
        Ioc.Register("Commands.Rotate", _ => rotateCommand.Object);

        new RegisterIoCDependencyMacroMoveRotate().Execute();

        var command = Ioc.Resolve<ICommand>("Macro.Rotate");

        Assert.IsType<MacroCommand>(command);
        command.Execute();
        rotateCommand.Verify(c => c.Execute(), Times.Once);
    }
}
