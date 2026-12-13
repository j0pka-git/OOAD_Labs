namespace SpaceBattle;

public sealed class FireCommand : ICommand
{
    private readonly IGameObjectRepository _repository;
    private readonly IMovingObject _positionSource;
    private readonly IRotatingObject _directionSource;
    private readonly int _speed;
    private readonly string _torpedoId;

    public FireCommand(
        IGameObjectRepository repository,
        IMovingObject positionSource,
        IRotatingObject directionSource,
        int speed,
        string torpedoId)
    {
        _repository = repository;
        _positionSource = positionSource;
        _directionSource = directionSource;
        _speed = speed;
        _torpedoId = torpedoId;
    }

    public void Execute()
    {
        var torpedo = new PhotonTorpedo(_positionSource.Position, _directionSource.Direction, _speed);
        _repository.Add(_torpedoId, torpedo);
    }
}
