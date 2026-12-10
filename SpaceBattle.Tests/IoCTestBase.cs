namespace SpaceBattle.Tests;

public abstract class IoCTestBase : IDisposable
{
    protected IoCTestBase()
    {
        Ioc.BeginScope();
    }

    public void Dispose()
    {
        Ioc.EndScope();
    }
}
