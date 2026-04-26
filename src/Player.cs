public class Player
{
    public string Name {get; private set; }
    public Tuple<int, int> Position {get; set; }

    public Player(string name)
    {
        this.Name = name;
        this.Position = new Tuple<int, int>(0,0);
    }
}