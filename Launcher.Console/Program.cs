using Library.ConsoleLauncher;
using Library.Logics;

// CreateTicTacGame();
CreateSnake3Game();
// var game = ConsoleRunner.CreateSnake3Game();
// var game = ConsoleRunner.CreateTetrisGame(); 


static void CreateSnake3Game()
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

static void CreateTicTacGame()
{
	var inputSource = new ConsoleInputSource();
	var outputSource = new ConsoleOutputSource();
	var ticTac = new TicTac(inputSource, outputSource);
}

static void CreateTetrisGame()
{
	var inputSource = new ConsoleInputSource();
	var outputSource = new ConsoleOutputSource();
	var tetris = new Tetris(inputSource, outputSource);
}
