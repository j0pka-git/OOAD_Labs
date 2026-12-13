namespace SpaceBattle.Tests;

public class GameObjectRepositoryTests
{
    [Fact]
    public void Add_ThenGet_ReturnsSameObject()
    {
        var repository = new GameObjectRepository();
        var obj = new object();

        repository.Add("ship-1", obj);

        Assert.Same(obj, repository.Get("ship-1"));
    }

    [Fact]
    public void Get_MissingId_ThrowsKeyNotFoundException()
    {
        var repository = new GameObjectRepository();

        Assert.Throws<KeyNotFoundException>(() => repository.Get("missing"));
    }

    [Fact]
    public void Remove_ThenGet_ThrowsKeyNotFoundException()
    {
        var repository = new GameObjectRepository();
        repository.Add("ship-1", new object());

        repository.Remove("ship-1");

        Assert.Throws<KeyNotFoundException>(() => repository.Get("ship-1"));
    }

    [Fact]
    public void Objects_ContainsAllAddedObjects()
    {
        var repository = new GameObjectRepository();
        var first = new object();
        var second = new object();
        var third = new object();

        repository.Add("ship-1", first);
        repository.Add("ship-2", second);
        repository.Add("ship-3", third);

        var objects = repository.Objects;
        Assert.Equal(3, objects.Count);
        Assert.Contains(first, objects);
        Assert.Contains(second, objects);
        Assert.Contains(third, objects);
    }

    [Fact]
    public void Remove_Twice_DoesNotThrow()
    {
        var repository = new GameObjectRepository();
        repository.Add("ship-1", new object());

        repository.Remove("ship-1");
        var exception = Record.Exception(() => repository.Remove("ship-1"));

        Assert.Null(exception);
    }
}
