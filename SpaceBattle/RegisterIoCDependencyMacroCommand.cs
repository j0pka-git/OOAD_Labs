namespace SpaceBattle;

public sealed class RegisterIoCDependencyMacroCommand : ICommand
{
    public void Execute()
    {
        Ioc.Register("Commands.Macro", args => new MacroCommand((ICommand[])args[0]));
    }
}
