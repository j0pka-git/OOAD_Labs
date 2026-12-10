namespace SpaceBattle;

public sealed class RegisterIoCDependencyMoveCommand : ICommand
{
    public void Execute()
    {
        Ioc.Register("Commands.Move", args =>
        {
            var obj = args[0];
            var adapter = Ioc.Resolve<IMovingObject>("Adapters.IMovingObject", obj);
            return new MoveCommand(adapter);
        });
    }
}
