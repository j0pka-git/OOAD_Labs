namespace SpaceBattle;

public sealed class GameObjectRepository : IGameObjectRepository
{
    private readonly Dictionary<string, object> _objects = new();

    public void Add(string id, object obj)
    {
        _objects[id] = obj;
    }

    public object Get(string id)
    {
        return _objects[id];
    }

    public void Remove(string id)
    {
        _objects.Remove(id);
    }

    public IReadOnlyCollection<object> Objects => _objects.Values.ToList();
}
