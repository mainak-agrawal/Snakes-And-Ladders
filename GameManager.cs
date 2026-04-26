public class GameManager
{
    private Game game;
    public GameManager()
    {
        game = new Game();
    }

    public void Run()
    {
        game.InitGame();

        game.RunGame();
    }
}