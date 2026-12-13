namespace SpaceBattle;

public sealed class RegisterIoCDependencyFireCommand : ICommand
{
    public void Execute()
    {
        GameObjectRepository? repository = null;
        Ioc.Register("GameObjectRepository", _ => repository ??= new GameObjectRepository());

        Ioc.Register("Commands.Fire", args =>
        {
            var obj = args[0];
            var repo = Ioc.Resolve<IGameObjectRepository>("GameObjectRepository");
            var positionSource = Ioc.Resolve<IMovingObject>("Adapters.IMovingObject", obj);
            var directionSource = Ioc.Resolve<IRotatingObject>("Adapters.IRotatingObject", obj);
            return new FireCommand(repo, positionSource, directionSource, speed: 5, torpedoId: Guid.NewGuid().ToString());
        });
    }
}
