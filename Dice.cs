using System.Runtime.InteropServices;

public class Dice
{
    private int DiceCount = 1;
    public Dice()
    {
    }

    public Dice(int diceCount)
    {
        this.DiceCount = diceCount;
    }

    public int Roll()
    {
        int total = 0;
        for (int i=0; i < this.DiceCount; i++)
        {
            int current = new Random().Next(1, 6);
            total += current;
        }

        return total;
    }
}