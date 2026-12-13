using System.Text;
using SpaceBattle;

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;

var repo = new GameObjectRepository();
var queue = new CommandQueueReceiver();

var ship = new Ship
{
    Position = new Vector(4, 7),
    Velocity = new Vector(0, 0),
    Direction = new Angle(0),
    AngularVelocity = new Angle(0)
};
repo.Add("ship1", ship);

try
{
    new AuthorizedFireCommand(new Deny(), "p1", "ship1",
        new FireCommand(repo, ship, ship, 3, "nope")).Execute();
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("[auth] неавторизованный выстрел отклонён");
    Thread.Sleep(1000);
}

new AuthorizedFireCommand(new Allow(), "p1", "ship1",
    new FireCommand(repo, ship, ship, 3, "torpedo-1")).Execute();

var torpedo = (IMovingObject)repo.Get("torpedo-1");
var move = new MoveCommand(torpedo);
queue.Receive(move);
var game = new Game(repo, queue);

const int width = 34;
const int height = 15;
var trail = new HashSet<(int X, int Y)>();

try
{
    for (var tick = 0; tick < 60; tick++)
    {
        if (tick == 40)
        {
            queue.Remove(move);
        }

        game.Tick();

        var torpedoX = torpedo.Position[0];
        var torpedoY = torpedo.Position[1];
        var torpedoOnField = torpedoX >= 0 && torpedoX < width && torpedoY >= 0 && torpedoY < height;
        if (torpedoOnField)
        {
            trail.Add((torpedoX, torpedoY));
        }

        Console.Clear();
        Console.WriteLine(
            $"tick {tick,2}/59 | ship ({ship.Position[0]},{ship.Position[1]}) | " +
            $"torpedo ({torpedoX},{torpedoY}) | queue {queue.Count}");

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                char symbol;
                ConsoleColor color;
                if (x == ship.Position[0] && y == ship.Position[1])
                {
                    symbol = '@';
                    color = ConsoleColor.Cyan;
                }
                else if (torpedoOnField && x == torpedoX && y == torpedoY)
                {
                    symbol = '*';
                    color = ConsoleColor.Yellow;
                }
                else if (trail.Contains((x, y)))
                {
                    symbol = '.';
                    color = ConsoleColor.DarkGray;
                }
                else if ((x * 7 + y * 13) % 23 == 0)
                {
                    symbol = '+';
                    color = ConsoleColor.DarkBlue;
                }
                else
                {
                    symbol = ' ';
                    color = ConsoleColor.Gray;
                }

                Console.ForegroundColor = color;
                Console.Write(symbol);
            }

            Console.ResetColor();
            Console.WriteLine();
        }

        Thread.Sleep(120);
    }
}
finally
{
    Console.CursorVisible = true;
    Console.ResetColor();
}

Console.WriteLine("Готово.");

internal sealed class Ship : IMovingObject, IRotatingObject
{
    public Vector Position { get; set; } = new(0, 0);

    public Vector Velocity { get; set; } = new(0, 0);

    public Angle Direction { get; set; } = new(0);

    public Angle AngularVelocity { get; set; } = new(0);
}

internal sealed class Allow : IAuthorization
{
    public bool CanFire(string playerId, string shipId) => true;
}

internal sealed class Deny : IAuthorization
{
    public bool CanFire(string playerId, string shipId) => false;
}
