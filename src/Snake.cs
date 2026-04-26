using System.Reflection;

public class Snake
{
    public Tuple<int, int> Mouth {get; private set;}
    public Tuple<int, int> Tail {get; private set;}

    // TODO: Validate if the arguments are valid - mouth should be higher in the board than tail
    public Snake(Tuple<int, int> mouth, Tuple<int, int> tail)
    {
        this.Mouth = mouth;
        this.Tail = tail;
    }

    // Check if a position is the mouth of this snake or not
    public bool IsMouth(int x, int y)
    {
        return x == this.Mouth.Item1 && y == this.Mouth.Item2;
    }

    public Tuple<int, int> GetTail()
    {
        return this.Tail;
    }
}