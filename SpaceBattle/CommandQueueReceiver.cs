namespace SpaceBattle;

public sealed class CommandQueueReceiver : ICommandQueue
{
    private readonly HashSet<ICommand> _commands = new();

    public int Count => _commands.Count;

    public IReadOnlyCollection<ICommand> Commands => _commands.ToArray();

    public void Receive(ICommand command) => _commands.Add(command);

    public bool Contains(ICommand command) => _commands.Contains(command);

    public bool Remove(ICommand command) => _commands.Remove(command);
}