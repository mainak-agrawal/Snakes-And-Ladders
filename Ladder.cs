public class Ladder
{
    public Tuple<int, int> Head {get; private set;}
    public Tuple<int, int> Foot {get; private set;}

    public Ladder(Tuple<int, int> head, Tuple<int, int> foot)
    {
        this.Head = head;
        this.Foot = foot;
    }

    public bool IsFoot(int x, int y)
    {
        return x == this.Foot.Item1 && y == this.Foot.Item2;
    }

    public Tuple<int, int> GetHead()
    {
        return this.Head;
    }
}