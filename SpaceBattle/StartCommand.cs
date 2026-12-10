namespace SpaceBattle;

public sealed class StartCommand : ICommand
{
    private readonly string _operation;
    private readonly object _obj;

    public StartCommand(string operation, object obj)
    {
        _operation = operation;
        _obj = obj;
    }

    public void Execute()
    {
        var perTickCommand = Ioc.Resolve<ICommand>("Commands." + _operation, _obj);
        var receiver = Ioc.Resolve<ICommandReceiver>("Receiver.Queue");

        new SendCommand(perTickCommand, receiver).Execute();

        var index = Ioc.Resolve<Dictionary<(object obj, string op), ICommand>>("Queue.Index");
        index[(_obj, _operation)] = perTickCommand;
    }
}