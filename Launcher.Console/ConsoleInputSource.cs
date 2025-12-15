using Library.Logics;

namespace Library.ConsoleLauncher
{
    public class ConsoleInputSource : IInputSource
    {
        private ConsoleKey _keyPressed;
        public ConsoleKey Key => _keyPressed;
        public ConsoleInputSource()
        {
            _keyPressed = ConsoleKey.None;
        }
        public void ReadKey() => _keyPressed = Console.ReadKey(intercept: true).Key;

        public string ReadLine() => Console.ReadLine();

        public bool KeyAvailable => Console.KeyAvailable;
        
        
        // Уже предустановленные проперти. Не прерывают работу цикла.
        
        public bool EscapeKeyPressed => _keyPressed == ConsoleKey.Escape;
        public bool PauseKeyPressed => _keyPressed == ConsoleKey.Spacebar;
        public bool RightKeyPressed  => _keyPressed == ConsoleKey.D;
        public bool LeftKeyPressed  => _keyPressed == ConsoleKey.A;
        public bool DownKeyPressed  => _keyPressed == ConsoleKey.S;
    }
}
