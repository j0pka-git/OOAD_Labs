namespace SpaceBattle;

public static class Ioc
{
    private static readonly Dictionary<string, Func<object[], object>> RootStrategies = new();
    private static readonly Stack<Dictionary<string, Func<object[], object>>> Scopes = new();

    public static void BeginScope()
    {
        Scopes.Push(new Dictionary<string, Func<object[], object>>());
    }

    public static void EndScope()
    {
        if (Scopes.Count == 0)
        {
            throw new InvalidOperationException("No active IoC scope to end.");
        }

        Scopes.Pop();
    }

    public static void Register(string dependency, Func<object[], object> strategy)
    {
        CurrentStrategies[dependency] = strategy;
    }

    public static T Resolve<T>(string dependency, params object[] args)
    {
        foreach (var strategies in Scopes)
        {
            if (strategies.TryGetValue(dependency, out var scopedStrategy))
            {
                return (T)scopedStrategy(args);
            }
        }

        if (RootStrategies.TryGetValue(dependency, out var strategy))
        {
            return (T)strategy(args);
        }

        throw new InvalidOperationException($"Dependency '{dependency}' is not registered.");
    }

    private static Dictionary<string, Func<object[], object>> CurrentStrategies =>
        Scopes.Count > 0 ? Scopes.Peek() : RootStrategies;
}
