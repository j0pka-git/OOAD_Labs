namespace SpaceBattle;

public interface IAuthorization
{
    bool CanFire(string playerId, string shipId);
}
