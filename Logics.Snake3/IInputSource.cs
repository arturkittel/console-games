namespace Library.Logics
{
    public interface IInputSource
    {
        public ConsoleKey Key { get; }
        public void ReadKey();
        public string ReadLine();
        public bool KeyAvailable { get; }
        public bool EscapeKeyPressed { get; }
        public bool PauseKeyPressed { get; }
        public bool RightKeyPressed { get; }
        public bool LeftKeyPressed { get; }
        public bool DownKeyPressed { get; }
    }
}
