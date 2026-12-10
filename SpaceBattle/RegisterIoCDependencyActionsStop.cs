namespace SpaceBattle;

public sealed class RegisterIoCDependencyActionsStop : ICommand
{
    public void Execute()
    {
        Ioc.Register("Actions.Stop", args =>
        {
            var operation = (string)args[0];
            var obj = args[1];
            return new StopCommand(operation, obj);
        });
    }
}
