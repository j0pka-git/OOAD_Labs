namespace SpaceBattle;

public sealed class CommandInjectableCommand : ICommand, ICommandInjectable
{
    private ICommand? _injectedCommand;

    public void Inject(ICommand command)
    {
        _injectedCommand = command;
    }

    public void Execute()
    {
        if (_injectedCommand is null)
        {
            throw new InvalidOperationException(
                "Команда не внедрена: вызовите Inject перед Execute.");
        }

        _injectedCommand.Execute();
    }
}
