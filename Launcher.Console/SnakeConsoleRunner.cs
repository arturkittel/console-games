using Library.Logics;

namespace Library.ConsoleLauncher;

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


