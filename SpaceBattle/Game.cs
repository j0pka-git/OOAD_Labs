namespace SpaceBattle;

public sealed class Game
{
    public IGameObjectRepository Repository { get; }

    public ICommandQueue Queue { get; }

    public Game(IGameObjectRepository repository, ICommandQueue queue)
    {
        Repository = repository;
        Queue = queue;
    }

    public void Tick()
    {
        Array.ForEach(Queue.Commands.ToArray(), command => command.Execute());
    }
}
