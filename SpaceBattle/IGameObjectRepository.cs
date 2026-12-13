namespace SpaceBattle;

public interface IGameObjectRepository
{
    void Add(string id, object obj);

    object Get(string id);

    void Remove(string id);

    IReadOnlyCollection<object> Objects { get; }
}
