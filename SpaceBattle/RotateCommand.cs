namespace SpaceBattle;

public sealed class RotateCommand : ICommand
{
    private readonly IRotatingObject _rotatingObject;

    public RotateCommand(IRotatingObject rotatingObject)
    {
        _rotatingObject = rotatingObject;
    }

    public void Execute()
    {
        _rotatingObject.Direction = _rotatingObject.Direction + _rotatingObject.AngularVelocity;
    }
}
