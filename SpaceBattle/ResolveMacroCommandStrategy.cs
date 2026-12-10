namespace SpaceBattle;

public sealed class ResolveMacroCommandStrategy
{
    private readonly string _operation;

    public ResolveMacroCommandStrategy(string operation)
    {
        _operation = operation;
    }

    public object Resolve(object[] args)
    {
        var specs = Ioc.Resolve<string[]>($"Specs.{_operation}");
        var commands = specs.Select(name => Ioc.Resolve<ICommand>(name)).ToArray();
        return new MacroCommand(commands);
    }
}
