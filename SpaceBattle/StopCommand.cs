namespace SpaceBattle;

public sealed class StopCommand : ICommand
{
    private readonly string _operation;
    private readonly object _obj;

    public StopCommand(string operation, object obj)
    {
        _operation = operation;
        _obj = obj;
    }

    public void Execute()
    {
        var index = Ioc.Resolve<IDictionary<(object obj, string op), ICommand>>("Queue.Index");

        if (!index.TryGetValue((_obj, _operation), out var perTickCommand))
        {
            return;
        }

        var queue = Ioc.Resolve<ICommandQueue>("Receiver.Queue");
        queue.Remove(perTickCommand);
        index.Remove((_obj, _operation));
    }
}
