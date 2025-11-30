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
        "A",
        "B",
        "C"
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
        ConsoleWarp warp = new ConsoleWarp();
        ConsoleKey key = ConsoleKey.None;
        while(key != ConsoleKey.Escape)
        {
            Console.Clear();
            Console.WriteLine(NextLyrics());
            Thread.Sleep(1500);
            Run(warp);
        }

    }
    
    // Можно ведь отвязаться от консольного ввода    
    private void Run(ConsoleWarp warp)
    {
        // Initialize indexed array 
        IndexedArray arr = new IndexedArray(19, CharacterContent.Field, warp); 

        // Initialize game info 
        GameInfo info = new GameInfo(arr);
        
        // Initialize snake rules
        var snake = GameRules.CreateSnake(arr, info);
        GameRules.CreateRandomFood(arr, snake);

        Thread.Sleep(1500);

        // Initialize game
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
                var newDirection = GameRules.KeyToDirection(key, currentDirection);
                currentDirection = GameRules.ChangeDirection(currentDirection, newDirection);
                startOfMovement = false;
            }
            // Вот как найти MoveSnake recursively?
            GameRules.MoveSnake(currentDirection, snake, arr, ref isThisIsTheEnd);
            Thread.Sleep(125);
            startOfMovement = true;
            info.Ticks++;
        }
    }

}


