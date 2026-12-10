namespace SpaceBattle;

public sealed class CommandQueueReceiver : ICommandReceiver
{
    private readonly HashSet<ICommand> _commands = new();

    public int Count => _commands.Count;

    public void Receive(ICommand command) => _commands.Add(command);

    public bool Contains(ICommand command) => _commands.Contains(command);

    public bool Remove(ICommand command) => _commands.Remove(command);
}