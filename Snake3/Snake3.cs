using Library.Logics;

namespace Library.ConsoleView;

public class Snake3 
{

    #region public creating methods

    public static Snake3 CreateGame() => new Snake3();

    #endregion

        #region Lyrics

    List<string> Lyrics = new List<string>()
    {
        "Brain implosion energy",
        "Ten thousand gramms of pure coffeine",
        "Cause you can't overthink if your heart stops"
    };
    int lyricsIndex = -1;
    private string NextLyrics()
    {
        if(lyricsIndex++ >= Lyrics.Count - 1)
        {
            lyricsIndex = 0;
        }
        return Lyrics[lyricsIndex];
    }
        #endregion

    internal Snake3()
    {
        ConsoleKey key = ConsoleKey.None;
        while(key != ConsoleKey.Escape)
        {
            Console.Clear();
            Console.WriteLine(NextLyrics());
            Thread.Sleep(1500);
            Run();
        }

    }
   
    private void Run()
    {
        IndexedArray arr = new IndexedArray(19, CharacterContent.Field, new ConsoleWarp());
        GameInfo info = new GameInfo(arr);
        SnakeRules rules = new SnakeRules();
        var snake = rules.GetSnakePosition(arr, info);
        rules.CreateRandomFood(arr, snake);
        Thread.Sleep(1500);

        ConsoleKey key = ConsoleKey.None; 
        Direction currentDirection = Direction.Right;
        bool isThisIsTheEnd = false;
        bool startOfMovement = true;
        bool isPaused = false;
        info.GameStatus = !isPaused; 
        while (key != ConsoleKey.Escape && !isThisIsTheEnd)
        {
            while(Console.KeyAvailable)
            {

                key = Console.ReadKey(intercept: true).Key;
                if(key == ConsoleKey.Spacebar)
                {
                    isPaused = !isPaused;
                    info.GameStatus = !isPaused; 
                }
            }
            if(isPaused)
            {
                continue;
            }
            if(startOfMovement)
            {
                var newDirection = rules.KeyToDirection(key, currentDirection);
                currentDirection = rules.ChangeDirection(currentDirection, newDirection);
                startOfMovement = false;
            }
            rules.MoveSnake(currentDirection, snake, arr, ref isThisIsTheEnd);
            Thread.Sleep(125);
            startOfMovement = true;
            info.Ticks++;
        }
    }

}


