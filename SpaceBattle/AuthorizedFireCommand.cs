namespace SpaceBattle;

public sealed class AuthorizedFireCommand : ICommand
{
    private readonly IAuthorization _auth;
    private readonly string _playerId;
    private readonly string _shipId;
    private readonly ICommand _inner;

    public AuthorizedFireCommand(IAuthorization auth, string playerId, string shipId, ICommand inner)
    {
        _auth = auth;
        _playerId = playerId;
        _shipId = shipId;
        _inner = inner;
    }

    public void Execute()
    {
        if (!_auth.CanFire(_playerId, _shipId))
        {
            throw new UnauthorizedAccessException();
        }

        _inner.Execute();
    }
}
