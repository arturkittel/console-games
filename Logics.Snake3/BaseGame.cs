namespace Library.Logics
{
    /// <summary>
    /// Базовый класс, для всех игр
    /// </summary>
    public abstract class BaseGame
    {

        protected IInputSource _inputSource;
        protected IOutputSource _outputSource;
        protected IndexedArray _indexedArray;

        protected GameStatus _status;

        public IndexedArray Array { get => _indexedArray; }

        public BaseGame(IInputSource input, IOutputSource output)
        {
            _inputSource = input;
            _outputSource = output;
            _status = GameStatus.Initialize;
            InitializeIndexedArray();
        }

        public abstract void InitializeIndexedArray();

        public virtual void Run()
        {

        }
        protected abstract bool IsGameOver { get; }
        protected virtual bool GameMainCondition { get; }
        protected abstract void Pause();
        protected abstract void Move();
        protected virtual void Sleep() => Thread.Sleep(150);
        protected abstract void HandleInput();
        protected bool IsPaused => _status == GameStatus.Paused;
   }

    public class Game : BaseGame
    {
        private static Game _mainGameInstance;
        public static Game MainGame
        {
            get
            {
                return _mainGameInstance;
            }
        }

        public Game(IInputSource input, IOutputSource output) : base(input, output)
        {
            _mainGameInstance = this;
        }

        public override void InitializeIndexedArray()
        {
        }

        protected override bool IsGameOver => false;
        protected override bool GameMainCondition => !IsGameOver && !_inputSource.EscapeKeyPressed;
        protected override void Pause()
        {
            if(_status == GameStatus.Running)
            {
                _status = GameStatus.Paused;
            }
            else if(_status == GameStatus.Paused)
            {
                _status = GameStatus.Running;
            }
        }

        public override void Run()
        {
            while(GameMainCondition)
            {
                while(_inputSource.KeyAvailable)
                {
                    _inputSource.ReadKey();
                    if(_inputSource.PauseKeyPressed)
                    {
                        Pause();
                    }
                    HandleInput();
                }
                if(IsPaused)
                {
                    continue;
                }
                Move();
                Sleep();
            }
        }

        protected override void HandleInput()
        {

        }

        protected override void Move()
        {

        }
    }
}
