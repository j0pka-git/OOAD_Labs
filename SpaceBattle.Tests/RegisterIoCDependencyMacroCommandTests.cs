using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyMacroCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandsMacro_ReturnsMacroCommandExecutingAllCommands()
    {
        var firstCommand = new Mock<ICommand>();
        var secondCommand = new Mock<ICommand>();
        var commands = new[] { firstCommand.Object, secondCommand.Object };

        new RegisterIoCDependencyMacroCommand().Execute();

        // Каст к object обязателен: иначе ICommand[] из-за ковариации массивов
        // будет принят за сам params-массив args, а не за его первый элемент.
        var command = Ioc.Resolve<ICommand>("Commands.Macro", (object)commands);

        Assert.IsType<MacroCommand>(command);
        command.Execute();
        firstCommand.Verify(c => c.Execute(), Times.Once);
        secondCommand.Verify(c => c.Execute(), Times.Once);
    }
}
