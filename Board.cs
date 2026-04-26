using System.ComponentModel.DataAnnotations;
using System.IO.Compression;
using System.Security.Cryptography.X509Certificates;

public class Board
{
    private List<Snake> Snakes = new List<Snake>();
    private List<Ladder> Ladders = new List<Ladder>();
    private int BoardSideLength = 10;
    private Tuple<int, int> LastTile;
    public Board()
    {
        this.LastTile = new Tuple<int, int>(0,0);
    }

    public void InitBoard()
    {
        // Take input for board size
        InitBoardSize();

        // Since board size is now known we can set the last tile accordingly
        SetLastTile();

        InitSnakes();

        InitLadders();
    }

    public bool Move(Player player, int moveBy)
    {
        var currentPos = player.Position;
        int x = currentPos.Item1; int y = currentPos.Item2;
        int left = moveBy;
        while (left > 0)
        {
            if (x % 2 == 0)
            {
                if (y + left < this.BoardSideLength)
                {
                    y += left;
                    left = 0;
                }
                else
                {
                    x += 1;
                    if (x == BoardSideLength) break;
                    left = left - (BoardSideLength - y);
                    y = BoardSideLength - 1;
                }
            }
            else
            {
                if (y - left >= 0)
                {
                    y = y - left;
                    left = 0;
                }
                else
                {
                    x += 1;
                    if (x == BoardSideLength) break;
                    left = left - (y + 1);
                    y = 0;
                }
            }
        }

        if (left > 0)
        {
            // overshot
            Console.WriteLine($"Skipping turn since Player {player.Name} overshot the board");
            return false;
        }

        player.Position = new Tuple<int, int>(x, y);

        if (CheckIfWon(x, y)) return true;

        if (CheckSnakes(player, x, y))
        {
            Console.WriteLine($"Uh oh! Player {player.Name} bit by Snake at ({x}, {y})!! Dropped to ({player.Position.Item1}, {player.Position.Item2}).");
        }

        if (CheckLadders(player, x, y))
        {
            Console.Write($"Woohoo!! Player {player.Name} climbed ladder from ({x}, {y}) to ({player.Position.Item1}, {player.Position.Item2}).");
        }

        return CheckIfWon(player.Position.Item1, player.Position.Item2);
    }

    public void Print(List<Player> players) {
        this.PrintBoard(players);
    }

    // Check Snakes
    private bool CheckSnakes(Player player, int x, int y)
    {
        foreach (var s in Snakes) {
            if (s.IsMouth(x, y))
            {
                player.Position = s.GetTail();
                return true;
            }
        }

        return false;
    }

    private bool CheckLadders(Player player, int x, int y)
    {
        foreach (var l in Ladders) {
            if (l.IsFoot(x, y))
            {
                player.Position = l.GetHead();
                return true;
            }
        }

        return false;
    }

    private bool CheckIfWon(int x, int y)
    {
        return x == LastTile.Item1 && y == LastTile.Item2;
    }

    private void InitBoardSize()
    {
        Console.WriteLine("Enter side length of board size (default is 10 if no input is given):");
        var input = Console.ReadLine();
        if (!string.IsNullOrEmpty(input) && int.TryParse(input, out var value) && (value > 2))
        {
            this.BoardSideLength = value;
        }
    }

    private void InitSnakes()
    {
        Console.WriteLine("Enter number of Snakes:");
        var input = Console.ReadLine();
        int value = 0;
        if (string.IsNullOrEmpty(input) || !int.TryParse(input, out value) || value < 0)
        {
            throw new ArgumentException("Number of Snakes must be a positive integer!");
        }

        for (int i = 0; i < value; i++)
        {
            // Take input for snake coordinates and create new snake
            (int x, int y) = TakeCoordinatesAsInput("Snake's mouth", i+1);
            (int a, int b) = TakeCoordinatesAsInput("Snake's tail", i+1);
            Snakes.Add(new Snake(new Tuple<int, int>(x, y), new Tuple<int, int>(a, b)));
        }
    }

    private void InitLadders()
    {
        Console.WriteLine("Enter number of Ladders:");
        var input = Console.ReadLine();
        int value = 0;
        if (string.IsNullOrEmpty(input) || !int.TryParse(input, out value) || value < 0)
        {
            throw new ArgumentException("Number of Ladders must be a positive integer!");
        }

        for (int i = 0; i < value; i++)
        {
            // Take input for ladder coordinates and create new ladder
            (int x, int y) = TakeCoordinatesAsInput("Ladder's foot", i+1);
            (int a, int b) = TakeCoordinatesAsInput("Ladder's head", i+1);
            Ladders.Add(new Ladder(new Tuple<int, int>(a, b), new Tuple<int, int>(x, y)));
        }
    }

    private (int x, int y) TakeCoordinatesAsInput(string entity, int n)
    {
        Console.WriteLine($"Enter comma-separated coordinates for {entity} no. {n} between (0,0) and ({BoardSideLength-1},{BoardSideLength-1})");
        string input = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(input))
        {
            throw new ArgumentException("Input cannot be empty!");
        }

        // Remove brackets if present
        input = input.Trim('(', ')');

        var coordinates = input.Split(',');
        if (coordinates.Length != 2)
        {
            throw new ArgumentException("Please provide exactly 2 coordinates separated by comma.");
        }
        
        if (!int.TryParse(coordinates[0].Trim(), out int x) || !int.TryParse(coordinates[1].Trim(), out int y))
        {
            throw new ArgumentException("Coordinates must be valid integers.");
        }
        
        if (x < 0 || y < 0)
        {
            throw new ArgumentException("Coordinates cannot be negative.");
        }
        
        if (x >= BoardSideLength || y >= BoardSideLength)
        {
            throw new ArgumentException($"Coordinates must be within board bounds (0,0) to ({BoardSideLength-1},{BoardSideLength-1}).");
        }

        return (x, y);
    }

    private void SetLastTile()
    {
        if (this.BoardSideLength % 2 == 0)
        {
            this.LastTile = new Tuple<int, int>(BoardSideLength -1, 0);
        }
        else
        {
            this.LastTile = new Tuple<int, int>(BoardSideLength -1, BoardSideLength - 1);
        }
    }

    private void PrintBoard(List<Player> players)
    {
        int n = BoardSideLength;
        int cellWidth = 26;

        var snakePairs = new List<((int x, int y) mouth, (int x, int y) tail)>();
        var ladderPairs = new List<((int x, int y) foot, (int x, int y) head)>();

        for (int i = 0; i < Snakes.Count; i++)
        {
            var mouth = Snakes[i].Mouth;
            var tail = Snakes[i].Tail;
            snakePairs.Add(((mouth.Item1, mouth.Item2), (tail.Item1, tail.Item2)));
        }

        for (int i = 0; i < Ladders.Count; i++)
        {
            var foot = Ladders[i].Foot;
            var head = Ladders[i].Head;
            ladderPairs.Add(((foot.Item1, foot.Item2), (head.Item1, head.Item2)));
        }

        var snakeMouthAt = new Dictionary<(int x, int y), List<int>>();
        var snakeTailAt = new Dictionary<(int x, int y), List<int>>();
        var snakePathAt = new Dictionary<(int x, int y), List<int>>();
        for (int i = 0; i < snakePairs.Count; i++)
        {
            int id = i + 1;
            AddMarker(snakeMouthAt, snakePairs[i].mouth, id);
            AddMarker(snakeTailAt, snakePairs[i].tail, id);

            var path = GetLinePoints(snakePairs[i].mouth, snakePairs[i].tail);
            for (int p = 1; p < path.Count - 1; p++)
            {
                AddMarker(snakePathAt, path[p], id);
            }
        }

        var ladderFootAt = new Dictionary<(int x, int y), List<int>>();
        var ladderHeadAt = new Dictionary<(int x, int y), List<int>>();
        var ladderPathAt = new Dictionary<(int x, int y), List<int>>();
        for (int i = 0; i < ladderPairs.Count; i++)
        {
            int id = i + 1;
            AddMarker(ladderFootAt, ladderPairs[i].foot, id);
            AddMarker(ladderHeadAt, ladderPairs[i].head, id);

            var path = GetLinePoints(ladderPairs[i].foot, ladderPairs[i].head);
            for (int p = 1; p < path.Count - 1; p++)
            {
                AddMarker(ladderPathAt, path[p], id);
            }
        }

        var playersByCell = new Dictionary<(int x, int y), List<string>>();
        foreach (var player in players)
        {
            var pos = (player.Position.Item1, player.Position.Item2);
            if (!playersByCell.ContainsKey(pos))
            {
                playersByCell[pos] = new List<string>();
            }

            playersByCell[pos].Add(player.Name);
        }

        string horizontal = BuildHorizontalBorder(n, cellWidth);
        Console.WriteLine();
        Console.WriteLine(horizontal);

        for (int x = n - 1; x >= 0; x--)
        {
            string line1 = "|";
            string line2 = "|";
            string line3 = "|";

            for (int y = 0; y < n; y++)
            {
                var pos = (x, y);
                string cellTitle = $"({x},{y})";

                var markers = new List<string>();
                if (snakeMouthAt.ContainsKey(pos))
                {
                    foreach (var id in snakeMouthAt[pos])
                    {
                        var end = snakePairs[id - 1].tail;
                        markers.Add($"S{id}M->{end.x},{end.y}");
                    }
                }

                if (snakeTailAt.ContainsKey(pos))
                {
                    foreach (var id in snakeTailAt[pos])
                    {
                        markers.Add($"S{id}T");
                    }
                }

                if (snakePathAt.ContainsKey(pos))
                {
                    foreach (var id in snakePathAt[pos])
                    {
                        markers.Add($"S{id}");
                    }
                }

                if (ladderFootAt.ContainsKey(pos))
                {
                    foreach (var id in ladderFootAt[pos])
                    {
                        var end = ladderPairs[id - 1].head;
                        markers.Add($"L{id}F->{end.x},{end.y}");
                    }
                }

                if (ladderHeadAt.ContainsKey(pos))
                {
                    foreach (var id in ladderHeadAt[pos])
                    {
                        markers.Add($"L{id}H");
                    }
                }

                if (ladderPathAt.ContainsKey(pos))
                {
                    foreach (var id in ladderPathAt[pos])
                    {
                        markers.Add($"L{id}");
                    }
                }

                string markerText = markers.Count == 0 ? "-" : string.Join(" ", markers);
                string playerText = "-";
                if (playersByCell.ContainsKey(pos))
                {
                    playerText = "P:" + string.Join(",", playersByCell[pos]);
                }

                line1 += " " + Fit(cellTitle, cellWidth - 1) + "|";
                line2 += " " + Fit(markerText, cellWidth - 1) + "|";
                line3 += " " + Fit(playerText, cellWidth - 1) + "|";
            }

            Console.WriteLine(line1);
            Console.WriteLine(line2);
            Console.WriteLine(line3);
            Console.WriteLine(horizontal);
        }

        Console.WriteLine("Legend: S#M=snake mouth, S#T=snake tail, L#F=ladder foot, L#H=ladder head, P=players");

        static void AddMarker(Dictionary<(int x, int y), List<int>> map, (int x, int y) pos, int id)
        {
            if (!map.ContainsKey(pos))
            {
                map[pos] = new List<int>();
            }

            map[pos].Add(id);
        }

        static string Fit(string value, int width)
        {
            if (value.Length <= width)
            {
                return value.PadRight(width);
            }

            if (width <= 3)
            {
                return value.Substring(0, width);
            }

            return value.Substring(0, width - 3) + "...";
        }

        static string BuildHorizontalBorder(int sideLength, int width)
        {
            string horizontal = "+";
            for (int i = 0; i < sideLength; i++)
            {
                horizontal += new string('-', width) + "+";
            }

            return horizontal;
        }

        static List<(int x, int y)> GetLinePoints((int x, int y) start, (int x, int y) end)
        {
            var points = new List<(int x, int y)>();
            int x0 = start.x;
            int y0 = start.y;
            int x1 = end.x;
            int y1 = end.y;

            int dx = Math.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                points.Add((x0, y0));
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = 2 * err;
                if (e2 >= dy)
                {
                    err += dy;
                    x0 += sx;
                }

                if (e2 <= dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }

            return points;
        }
    }
}