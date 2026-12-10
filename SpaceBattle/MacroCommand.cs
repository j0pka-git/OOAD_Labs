namespace SpaceBattle;

public sealed class MacroCommand : ICommand
{
    private readonly ICommand[] _commands;

    public MacroCommand(ICommand[] commands)
    {
        _commands = commands;
    }

    public void Execute()
    {
        Array.ForEach(_commands, command => command.Execute());
    }
}
