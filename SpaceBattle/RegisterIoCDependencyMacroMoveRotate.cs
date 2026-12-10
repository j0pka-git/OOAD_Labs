namespace SpaceBattle;

public sealed class RegisterIoCDependencyMacroMoveRotate : ICommand
{
    public void Execute()
    {
        Ioc.Register("Macro.Move", new ResolveMacroCommandStrategy("Move").Resolve);
        Ioc.Register("Macro.Rotate", new ResolveMacroCommandStrategy("Rotate").Resolve);
    }
}
