using Library.Logics;

namespace Library.ConsoleView;

public class SnakeConsoleRunner
{
    #region public creating methods

    public static SnakeConsoleRunner CreateGame() => new SnakeConsoleRunner();

    #endregion

    internal SnakeConsoleRunner()
    {
        ConsoleOutputSource outputSource = new ConsoleOutputSource();
        ConsoleKey key = ConsoleKey.None;
        while(key != ConsoleKey.Escape)
        {
            Console.Clear();
            Console.WriteLine("Oops");
            Thread.Sleep(1500);

            IInputSource inputSource = new ConsoleInputSource();
            var conf = new Configuration()
            {
                Background = CharacterContent.Field,
                GameSize = 24
            };

            var game = new SnakeGame(inputSource, outputSource, conf);
            Thread.Sleep(1500);
            game.Run();
        }
    }
}

// Когда я буду использовать новые классы ConsoleWarp
// Нужен будет новый приемик IConsoleManipulator
// Куда нужно будет заправлять вывод (например в графический источник)
public class ConsoleOutputSource : IOutputSource 
{
   public void SetCursorPosition(int x, int y) 
   {
       Console.SetCursorPosition(x, y);
   }

   public void Write(char symbol)
   {
      Console.Write(symbol);
   }

   public void Write(string str)
   {
       Console.Write(str);
   }

   public void Clear()
   {
      Console.Clear();
   }
}

public class ConsoleInputSource : IInputSource
{
    private ConsoleKey _keyPressed;
    public ConsoleKey Key => _keyPressed;
    public ConsoleInputSource()
    {
        _keyPressed = ConsoleKey.None;
    }
    public void ReadKey() => _keyPressed = Console.ReadKey(intercept: true).Key;
    public bool KeyAvailable => Console.KeyAvailable;
    public bool EscapeKeyPressed => _keyPressed == ConsoleKey.Escape;
    public bool PauseKeyPressed => _keyPressed == ConsoleKey.Spacebar;
}
