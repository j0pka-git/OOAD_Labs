namespace SpaceBattle;

public sealed class RegisterIoCDependencyActionsStart : ICommand
{
    public void Execute()
    {
        ICommandQueue receiver = new CommandQueueReceiver();
        var index = new Dictionary<(object obj, string op), ICommand>();

        Ioc.Register("Receiver.Queue", _ => receiver);
        Ioc.Register("Queue.Index", _ => index);
        Ioc.Register("Actions.Start", args =>
        {
            var operation = (string)args[0];
            var obj = args[1];
            return new StartCommand(operation, obj);
        });
    }
}