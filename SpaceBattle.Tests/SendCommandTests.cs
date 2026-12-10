using Moq;

namespace SpaceBattle.Tests;

public class SendCommandTests
{
    [Fact]
    public void Execute_ReceiverReceivesSameCommandExactlyOnce()
    {
        var command = new Mock<ICommand>();
        var receiver = new Mock<ICommandReceiver>();
        var sendCommand = new SendCommand(command.Object, receiver.Object);

        sendCommand.Execute();

        receiver.Verify(r => r.Receive(command.Object), Times.Once);
        receiver.VerifyNoOtherCalls();
    }

    [Fact]
    public void Execute_ReceiveThrows_ExceptionPropagated()
    {
        var command = new Mock<ICommand>();
        var receiver = new Mock<ICommandReceiver>();
        receiver.Setup(r => r.Receive(It.IsAny<ICommand>())).Throws<InvalidOperationException>();
        var sendCommand = new SendCommand(command.Object, receiver.Object);

        Assert.Throws<InvalidOperationException>(() => sendCommand.Execute());

        receiver.Verify(r => r.Receive(command.Object), Times.Once);
        command.Verify(c => c.Execute(), Times.Never);
    }
}
