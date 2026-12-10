using Moq;

namespace SpaceBattle.Tests;

public class RegisterIoCDependencySendCommandTests : IoCTestBase
{
    [Fact]
    public void Execute_AfterRegistration_ResolveCommandsSend_ReturnsSendCommandThatSendsToReceiver()
    {
        var mockCommand = new Mock<ICommand>();
        var mockReceiver = new Mock<ICommandReceiver>();

        new RegisterIoCDependencySendCommand().Execute();

        var command = Ioc.Resolve<ICommand>("Commands.Send", mockCommand.Object, mockReceiver.Object);

        Assert.IsType<SendCommand>(command);

        command.Execute();

        mockReceiver.Verify(r => r.Receive(mockCommand.Object), Times.Once);
        mockReceiver.VerifyNoOtherCalls();
        mockCommand.VerifyNoOtherCalls();
    }
}
