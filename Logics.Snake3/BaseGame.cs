namespace Library.Logics
{
    /// <summary>
    /// Базовый класс, для всех игр
    /// </summary>
    public abstract class BaseGame
    {
        protected IInputSource _inputSource;
        protected IOutputSource _outputSource;

        // Почему IndexedArray должен быть везде?
        // А если есть игра, которая не использует 
        // Поклеточное отображение?

        public BaseGame(IInputSource input, IOutputSource output)
        {
            _inputSource = input;
            _outputSource = output;
        }

        public abstract void Run();
   }

    public class Game : BaseGame
    {
        #region Game Instance declaration

        private static Game _mainGameInstance;
        public static Game MainGame
        {
            get
            {
                return _mainGameInstance;
            }
        }

        #endregion

        protected GameStatus _status;
        protected IndexedArray _indexedArray;
        public IndexedArray Array { get => _indexedArray; }

        public Game(IInputSource input, IOutputSource output) : base(input, output)
        {
            _mainGameInstance = this;
            _status = GameStatus.Initialize;
            InitializeIndexedArray();
            // IndexedArray инициализируется через конфигурацию,
            // либо со стандартными размерами
            // можно использовать без параметров
        }

        public virtual void InitializeIndexedArray()
        {
        }

        protected virtual bool IsGameOver => false;
        protected virtual bool GameMainCondition { get => !IsGameOver && !_inputSource.EscapeKeyPressed; }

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

        protected virtual void HandleInput()
        {

        }

        protected virtual void Move()
        {

        }
        protected virtual void Pause()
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
        protected virtual void Sleep() => Thread.Sleep(150);
        protected bool IsPaused => _status == GameStatus.Paused;
    }
}
