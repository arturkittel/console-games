using Library.Logics;

namespace Library.ConsoleLauncher;

public class ConsoleRunner
{
    #region public creating methods

    public static ConsoleRunner CreateSnake3Game()
    {
        var runner = new ConsoleRunner();
        runner.RunSnake3Game();
        return runner;
    }

    public static ConsoleRunner CreateTicTacGame()
    {
        var runner = new ConsoleRunner();
        runner.RunTicTacGame();
        return runner;
    }

    public static ConsoleRunner CreateTetrisGame()
    {
        var runner = new ConsoleRunner();
        runner.RunTetrisGame();
        return runner;
    }

    #endregion

    #region construction
    internal ConsoleRunner()
    {
    }
    #endregion

    #region Run game methods    
    internal void RunSnake3Game()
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

    internal void RunTicTacGame()
    {
        var inputSource = new ConsoleInputSource();
        var outputSource = new ConsoleOutputSource();
        var ticTac = new TicTac(inputSource, outputSource);
    }

    internal void RunTetrisGame()
    {
        var inputSource = new ConsoleInputSource();
        var outputSource = new ConsoleOutputSource();
        var tetris = new Tetris(inputSource, outputSource);
    }
    #endregion
}


