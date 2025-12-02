namespace Library.Logics
{
    public class Configuration
    {
        public int GameSize { get; set; }
        public CharacterContent Background { get; set; }
    }
    #region snake rules

    public class SnakeGame 
    {
        private IInputSource _inputSource;

        private Snake _snake;
        private IndexedArray _arr;
        private GameInfo _info;
        private GameStatus _status;
        private Direction _direction;
        private bool _startOfMovement;

        public GameStatus Status => _status;
        public bool IsPaused => Status == GameStatus.Paused;
        public bool IsGameOver() => _status == GameStatus.Ended;

        public SnakeGame(IInputSource inputSource, IOutputSource outputSource, Configuration configuration)
        {
            _inputSource = inputSource;
            _arr = new IndexedArray(configuration.GameSize, configuration.Background.Character, outputSource);
            _info = new GameInfo(_arr);
            _snake = CreateSnake();
            CreateRandomFood();
            _status = GameStatus.Running;
            _direction = Direction.Right;
            _startOfMovement = true;
            _info.Ticks = 0;
            _info.GameStatus = true;
        }

        public void Run()
        {
            while(!_inputSource.EscapeKeyPressed && !IsGameOver())
            {
                while(_inputSource.KeyAvailable)
                {
                    _inputSource.ReadKey();
                    if(_inputSource.PauseKeyPressed)
                    {
                        Pause();
                    }
                }
                if(IsPaused)
                {
                    continue;
                }
                MoveSnake(_inputSource.Key);
                Thread.Sleep(125);
            }
        }

        public void Pause()
        {
            if(_status == GameStatus.Running)
            {
                _status = GameStatus.Paused;
                _info.GameStatus = false;
            }
            else if(_status == GameStatus.Paused)
            {
                _status = GameStatus.Running;
                _info.GameStatus = true;
            }
        }

        public void MoveSnake(ConsoleKey key)
        {
            if(_startOfMovement)
            {
                var newDirection = KeyToDirection(key, _direction);
                if(_direction == Direction.Right || _direction == Direction.Left)
                {
                    _direction = newDirection == Direction.Up || newDirection == Direction.Down ? newDirection : _direction;
                }
                else if(_direction == Direction.Down || _direction == Direction.Up)
                {
                    _direction = newDirection == Direction.Left || newDirection == Direction.Right ? newDirection : _direction;
                }
                _startOfMovement = false;
            }


            int speedX = 0;
            int speedY = 0;

            speedX = _direction == Direction.Right ? 1 : _direction == Direction.Left ? -1 : 0;
            speedY = _direction == Direction.Down ? 1 : _direction == Direction.Up ? -1 : 0;

            Point newPosition = _snake.Head.Position;
            newPosition.X += speedX;
            newPosition.Y += speedY;
            bool isInsideBoard = 
                newPosition.X < _arr.Size && newPosition.X >= 0 
                && newPosition.Y < _arr.Size && newPosition.Y >= 0;

            if (isInsideBoard)
            {
                if(_arr.GetPointValue(newPosition.X, newPosition.Y) == CharacterContent.Food.Character)
                {
                    _snake.AddHead(_arr, newPosition);
                    CreateRandomFood();
                }
                else if(_arr.GetPointValue(newPosition) == CharacterContent.Tail.Character)
                {
                    // game cancel resolutions
                    _status = GameStatus.Ended;
                }
                else
                {
                    _snake.MoveSnake(_direction);
                }
            }
            else
            {
                // game cancel Resolutions
                _status = GameStatus.Ended;
            }

            _startOfMovement = true;
            _info.Ticks++;
        }

        private void CreateRandomFood()
        {
            Random rand = new Random();
            var point = new Point(rand.Next(_arr.Size), rand.Next(_arr.Size));
            while(_snake.ContainsValue(point))
            {
                point = new Point(rand.Next(_arr.Size), rand.Next(_arr.Size));
            }
            _arr.SetPointValue(point.X, point.Y, CharacterContent.Food.Character);
        }

        private Snake CreateSnake()
        {
            var point = new Point(_arr.Size / 2, _arr.Size / 2);
            var head = new SnakeNode(_arr, x: point.X, y: point.Y, content: CharacterContent.Head.Character);
            var snake = new Snake(_info);
            snake.Head = head;
            return snake;
        }

        public static Direction KeyToDirection(ConsoleKey key, Direction direction)
        {
            if (key == ConsoleKey.RightArrow || key == ConsoleKey.L)
                return Direction.Right;
            else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.H)
                return Direction.Left;
            else if (key == ConsoleKey.UpArrow || key == ConsoleKey.K)
                return Direction.Up;
            else if (key == ConsoleKey.DownArrow || key == ConsoleKey.J)
                return Direction.Down;
            return direction;
        }

    }

    #endregion

    #region Snake

    public class Snake
    {

        private GameInfo _info;
        private int _length;
        public int Length => _length;
        public SnakeNode Head { get; set; }

        internal Snake(GameInfo info)
        {
            _info = info;
            _length = 1;
            
            if(info != null)
            {
                _info.Length = _length;
            }
        }

        internal void AddHead(IndexedArray arr, Point point)
        {
            SnakeNode newHead = new SnakeNode(arr, point.X, point.Y, '@');
            Head.Content = '+';
            newHead.Next = Head;
            Head = newHead;
            _length++;

            if(_info != null)
            {
                _info.Length = _length;
            }
        }

        internal void MoveSnake(Direction direction)
        {
            if(Head.Next == null)
            {
                Head.NextPosition(direction);
            }
            else
            {
                Point tmp1, tmp2;

                SnakeNode top = Head;
                tmp1 = top.Position; // сохраняем старую позицию змеи
                top.NextPosition(direction); // затем только эту позицию обновляем
                top = top.Next;
                while(top.Next != null)
                {
                    tmp2 = top.Position;
                    top.NewPosition(tmp1);
                    tmp1 = tmp2;
                    top = top.Next;
                }
                top.NewPosition(tmp1);
            }
        }

        internal bool ContainsValue(Point position)
        {
            SnakeNode top = Head;
            while(top.Next != null)
            {
                if(top.Position.Equals(position))
                    return true;
                top = top.Next;
            }

            if(top.Position.Equals(position))
                return true;
            return false;
        }

    }

    public class SnakeNode
    {
        private IndexedArray _arraySource;
        private char _content;
        private Point _point;

        public Point Position
        {
            get => _point;
        }

        public Char Content
        {
            get => _content;
            set
            {
                _content = value;
                _UpdateArraySource();
            }
        }

        public SnakeNode Next;

        public SnakeNode(IndexedArray arr, int x, int y, char content)
        {
            _arraySource = arr;
            _point = new Point() { X = x, Y = y };
            _content = content;
            _UpdateArraySource();
        }

        public void NextPosition(Direction direction)
        {
            _ClearArraySource();
            int x = direction == Direction.Right ? 1 : direction == Direction.Left ? -1 : 0;
            int y = direction == Direction.Down ? 1 : direction == Direction.Up ? -1 : 0;
            _point.X += x;
            _point.Y += y;
            _UpdateArraySource();
        }
        
        public void NewPosition(Point point)
        {
            _ClearArraySource();
            _point = point;
            _UpdateArraySource();
        }
       
        private void _ClearArraySource()
        {
            _arraySource.SetPointValue(_point.X, _point.Y, CharacterContent.Field.Character);
        }

        private void _UpdateArraySource()
        {
            _arraySource.SetPointValue(_point.X, _point.Y, _content);
        }

    }

    #endregion

    #region Entities

    public enum GameStatus
    {
        Running,
        Paused,
        Ended
    }

    public class CharacterContent 
    {
        private static Dictionary<char, CharacterContent> _source;

        static CharacterContent()
        {
            _source = new Dictionary<char, CharacterContent>();
        }
        public char Character { get; init; }

        public static CharacterContent Field 
        {
            get
            {
                if(!_source.ContainsKey('#'))
                {
                    _source.Add('#', new CharacterContent() { Character = '#' });
                }
                return _source['#'];
            }
        }
 
        public static CharacterContent Head 
        {
            get
            {
                if(!_source.ContainsKey('@'))
                {
                    _source.Add('@', new CharacterContent() { Character = '@' });
                }
                return _source['@'];
            }
        }


        public static CharacterContent Tail 
        {
            get
            {
                if(!_source.ContainsKey('+'))
                {
                    _source.Add('+', new CharacterContent() { Character = '+' });
                }
                return _source['+'];
            }
        }

        public static CharacterContent Food 
        {
            get
            {
                if(!_source.ContainsKey('t'))
                {
                    _source.Add('t', new CharacterContent() { Character = 't' });
                }
                return _source['t'];
            }
        }
    }

    public enum Direction
    {
        Right,
        Down,
        Left,
        Up
    }

    public struct Point
    {
        private int _x;
        private int _y;    
        public int X { get => _x; set => _x = value; }
        public int Y { get => _y; set => _y = value; }

        public Point()
        {

        }

        public Point(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;
            else
            {
                var point = (Point)obj;
                return this.X == point.X && this.Y == point.Y;
            }
        }

        public override string ToString() => $"x: {X}, y: {Y}";

    }
    #endregion

    #region IGameInfo

    public class GameInfo : IGameInfo
    {

        private int _ticks;
        private int _length;
        private bool _gameStatus;
        IndexedArray _arr;

        public GameInfo(IndexedArray arr)
        {
            _arr = arr;
        }

        public int Ticks
        {
            get => _ticks;
            set
            {
                _ticks = value;
                _arr.UpdateGameInfo(this);
            }
        }

        public int Length
        {
            get => _length;
            set
            {
                _length = value;
                _arr.UpdateGameInfo(this);
            }
        }

        public bool GameStatus
        {
            get => _gameStatus;
            set
            {
                _gameStatus = value;
                _arr.UpdateGameInfo(this);
            }
        }

        public override string ToString()
        {
            return $"Length is: {Length}\nTicks is: {Ticks}" +
                $"\nGame is: {(_gameStatus ? "running" : "paused ")}";
        }
    }


    public interface IGameInfo
    {

    }

    #endregion

    #region Indexed Array
    
    /// <summary>
    /// Массив X,Y проиндексированный как обычный линейный массив
    /// </summary>
    public class IndexedArray
    {

        private int _size;
        private char _backgroundCharacter;
        private char[] _arr;
        private IOutputSource _consoleOutputSource;

        public int Size { get => _size; }
        public char BackgroundCharacter { get => _backgroundCharacter; }
        public char[] Arr { get => _arr; }

        public char this[int i]
        {
            get => _arr[i];
            private set => _arr[i] = value;
        }

        public IndexedArray(int size, char background, 
                 IOutputSource consoleOutputSource)
        {
            _consoleOutputSource = consoleOutputSource;

            _size = size;
            _backgroundCharacter = background;
            _arr = new char[_size * _size];
            _consoleOutputSource.Clear();
            for(int X = 0; X < _size; X++)
            {
                for(int Y = 0; Y < _size; Y++)
                {
                    SetPointValue(X, Y, _backgroundCharacter);
                }
            }
        }

        public void Clear()
        {
            for(int X = 0; X < _size; X++)
            {
                for(int Y = 0; Y < _size; Y++)
                {
                    SetPointValue(X, Y, _backgroundCharacter);
                }
            }
        }
        
        public void SetPointValue(int X, int Y, char character)
        {
            if (X >= _size || X < 0 || Y >= _size || Y < 0)
            {
                throw new System.Exception("Out of size of indexed array");
            }
            int index = IndexExtensions.GetIndex(X, Y, _size);
            _arr[index] = character;
            _OutToConsole(X, Y, GetPointValue(X, Y));
        }

        public char GetPointValue(int x, int y)
        {
            var index = IndexExtensions.GetIndex(x, y, _size);
            return _arr[index];
        }

        public char GetPointValue(Point p)
        {
            var index = IndexExtensions.GetIndex(p.X, p.Y, _size);
            return _arr[index];
        }

        internal static class IndexExtensions
        {
            internal static int GetIndex(int x, int y, int depth)
            {
                return x + depth * y;
            }
            internal static int GetXFrom(int index, int depth)
            {
                return index % depth; 
            }
            internal static int GetYFrom(int index, int depth)
            {
                return index / depth;
            }
        }

        private void _OutToConsole(int x, int y, char symbol)
        {
            _consoleOutputSource.SetCursorPosition(x, y);
            _consoleOutputSource.Write(symbol);
        }

        public void UpdateGameInfo(IGameInfo info)
        {
            _consoleOutputSource.SetCursorPosition(0, Size);
            _consoleOutputSource.Write(info.ToString());
        }
    }


    #endregion

    #region InputSource

    public interface IInputSource
    {
        public ConsoleKey Key { get; }
        public void ReadKey();
        public bool KeyAvailable { get; }
        public bool EscapeKeyPressed { get; }
        public bool PauseKeyPressed { get; }
    }

    #endregion

    #region IOutputSource 

    public interface IOutputSource 
    {
       public void SetCursorPosition(int x, int y);
       public void Write(char symbol);
       public void Write(string str);
       public void Clear();
    }
    
    public class WindowOutputSource : IOutputSource 
    {
       public void SetCursorPosition(int x, int y) 
       {
       }

       public void Write(char symbol)
       {
       }

       public void Write(string str)
       {
       }

       public void Clear()
       {
       }
    }

    #endregion

    #region комментарии

        //internal void MoveSnakeRight(SnakeNode snake)
        //{
        //    SnakeNode top = snake;
        //    while(top.Next != null)
        //    {
        //        top.X++;
        //        top = top.Next;
        //        // Почему забыли жопу?
        //        // Вот сейчас надо подумать.

        //        // А если добавить в конец то отвалится башка
        //        //top.X++;
        //    }
        //    top.X++;
        //}


        /*
         * out bool isGameEnded
         * Работает с одной стороны как переменная.
         * Но будучи параметром, также является тем промежуточным значением,
         * которое мы имеем право передавать в метод из внешней вызывающей стороны.
         * 
         * Параметр out требует от нас, чтобы переменная была назначена (assigned) перед выходом
         * Т.е. мы не можем вернуть не присвоенное, не назнченное методом значение.
         * (Параметр ref не ставит такого требования).
         * 
         * ref - мы предполагаем, что определение произошло уже вне.
         * out - мы самостоятельно определяем назначенную нам переменную внутри
         *
         * ref - работает на Reference
         * out - на Output
         */

    #endregion
}
