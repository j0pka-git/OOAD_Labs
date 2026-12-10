namespace SpaceBattle;

public sealed class RegisterIoCDependencyRotateCommand : ICommand
{
    public void Execute()
    {
        Ioc.Register("Commands.Rotate", args =>
        {
            var obj = args[0];
            var adapter = Ioc.Resolve<IRotatingObject>("Adapters.IRotatingObject", obj);
            return new RotateCommand(adapter);
        });
    }
}
