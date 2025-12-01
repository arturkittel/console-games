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
    private void Run(ConsoleOutputSource warp)
    {
        // Initialize indexed array 
        IndexedArray arr = new IndexedArray(19, CharacterContent.Field, warp); 

        // Initialize game info 
        GameInfo info = new GameInfo(arr);
        info.Ticks = 5;
        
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


