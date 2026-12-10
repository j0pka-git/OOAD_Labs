using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencyCommandInjectableCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandInjectable_InjectAndExecute_CallsInjectedCommand()
    {
        var mockCommand = new Mock<ICommand>();

        new RegisterIoCDependencyCommandInjectableCommand().Execute();

        var cmd = Ioc.Resolve<ICommand>("Commands.CommandInjectable");

        Assert.IsType<CommandInjectableCommand>(cmd);

        ((ICommandInjectable)cmd).Inject(mockCommand.Object);
        cmd.Execute();

        mockCommand.Verify(c => c.Execute(), Times.Once);
        mockCommand.VerifyNoOtherCalls();
    }
}