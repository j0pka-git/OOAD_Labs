namespace SpaceBattle;

public interface ICommandQueue : ICommandReceiver
{
    bool Remove(ICommand command);

    bool Contains(ICommand command);

    int Count { get; }

    IReadOnlyCollection<ICommand> Commands { get; }
}
