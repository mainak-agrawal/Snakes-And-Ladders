using System.Runtime.InteropServices;

public class Game
{
    private Board board;
    private Dice dice;
    private List<Player> players = new List<Player>();
    private int playerCount = 0;
    private int currentTurnIndex = 0;

    public Game()
    {
        this.board = new Board();
        this.dice = new Dice();
    }

    public void InitGame()
    {
        // take input for player count and names
        InitPlayers();
        board.InitBoard();
    }

    public void RunGame()
    {
        // Add logic to manage turns, take inputs, move players on the board
        Console.WriteLine("Welcome to Snakes and Ladders!");
        Console.WriteLine("The game begins now");

        bool condition = false;
        string name = string.Empty;
        while (!condition)
        {
            board.Print(players);
            name = players[currentTurnIndex].Name;
            Console.WriteLine($"Player {name} is now playing");
            Console.WriteLine($"Press Enter to roll dice {name}");
            Console.ReadLine();
            var num = dice.Roll();
            Console.WriteLine($"{name} rolled {num}");

            condition = board.Move(players[currentTurnIndex], num);
            currentTurnIndex = (currentTurnIndex + 1) % playerCount;
        }

        Console.WriteLine($"{name} HAS WON THE GAME! CONGRATULATIONS {name}!!");
    }

    public void InitPlayers()
    {
        Console.WriteLine("Enter number of Players:");
        var input = Console.ReadLine();
        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out var value) && (value > 0))
        {
            this.playerCount = value;
        }
        else
        {
            throw new ArgumentException("Player Count must be a positive integer (at least 1)");
        }

        Console.WriteLine("Now names of Players will be entered in the order of their turn in the game");

        for (int i=0; i < playerCount; i++)
        {
            // TODO: validate for duplicate names
            Console.WriteLine($"Enter name of Player {i+1}:");
            string name = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Name of Player cannot be empty!");
            }

            players.Add(new Player(name));
        }
    }
}