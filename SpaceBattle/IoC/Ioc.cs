namespace SpaceBattle;

public static class Ioc
{
    private static readonly Dictionary<string, Func<object[], object>> Strategies = new();

    public static void Register(string dependency, Func<object[], object> strategy)
    {
        Strategies[dependency] = strategy;
    }

    public static T Resolve<T>(string dependency, params object[] args)
    {
        if (!Strategies.TryGetValue(dependency, out var strategy))
        {
            throw new InvalidOperationException($"Dependency '{dependency}' is not registered.");
        }

        return (T)strategy(args);
    }
}
