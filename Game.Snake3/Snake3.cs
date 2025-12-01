using Library.Logics;

namespace Library.ConsoleView;

public class Snake3 
{

    #region public creating methods

    public static Snake3 CreateGame() => new Snake3();

    #endregion

    internal Snake3()
    {
        ConsoleOutputSource outputSource = new ConsoleOutputSource();
        ConsoleKey key = ConsoleKey.None;
        while(key != ConsoleKey.Escape)
        {
            Console.Clear();
            Console.WriteLine("Oops");
            Thread.Sleep(1500);
            Run(outputSource);
        }

    }
    
    // Можно ведь отвязаться от консольного ввода    
    // GameRules должен перестать быть статическим
    private void Run(ConsoleOutputSource source)
    {
        // Initialize indexed array 
        IndexedArray arr = new IndexedArray(19, CharacterContent.Field, source); 

        // Initialize game info 
        GameInfo info = new GameInfo(arr);
        info.Ticks = 5;

        // Initialize snake rules
        var gameRules = new GameRules(arr);

        Thread.Sleep(1500);

        // Initialize game
        ConsoleKey key = ConsoleKey.None; 
        while (key != ConsoleKey.Escape && !gameRules.IsGameOver())
        {
            while(Console.KeyAvailable)
            {

                key = Console.ReadKey(intercept: true).Key;
                if(key == ConsoleKey.Spacebar)
                {
                    gameRules.Pause();
                }
            }
            if(gameRules.IsPaused)
            {
                continue;
            }
            gameRules.MoveSnake(key);
            Thread.Sleep(125);
            info.Ticks++;
        }
    }

}


