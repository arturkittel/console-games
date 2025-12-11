namespace Library.Logics
{
    /// <summary>
    /// Массив X,Y проиндексированный как обычный линейный массив
    /// </summary>
    public class IndexedArray
    {
        private int _size;
        private char _backgroundCharacter;
        private char[] _arr;
        private IOutputSource _consoleOutputSource;
        private IGameInfo _gameInfo;

        public int Size { get => _size; }
        public char BackgroundCharacter { get => _backgroundCharacter; }
        public char[] Arr { get => _arr; }

        public char this[int i]
        {
            get => _arr[i];
            private set => _arr[i] = value;
        }

        public IndexedArray(int size, char background, 
                 IOutputSource consoleOutputSource,
                 bool fillRequired = true)
        {
            _consoleOutputSource = consoleOutputSource;

            _size = size;
            _backgroundCharacter = background;
            _arr = new char[_size * _size];
            _consoleOutputSource.Clear();
            if(fillRequired)
            {
                Fill();
            }
            _gameInfo = new BaseGameInfo(this);
        }

        private void Fill()
        {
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

        #region IndexExtensions

        /// <summary>
        /// Расширения для работы с массивом индексирующем (x,y)
        /// </summary>
        internal static class IndexExtensions
        {
            /// <summary>
            /// Перевести (x,y) в index. (Нужно задать значение depth, 
            /// т.е. то значение по которому происходит деление идекса).
            /// </summary>
            internal static int GetIndex(int x, int y, int depth)
            {
                return x + depth * y;
            }

            /// <summary>
            /// Получить X из индекса по заданной глубине.
            /// </summary>
            internal static int GetXFrom(int index, int depth)
            {
                return index % depth; 
            }

            /// <summary>
            /// Получить Y из индекса по заданной глубине
            /// </summary>
            internal static int GetYFrom(int index, int depth)
            {
                return index / depth;
            }
        }

        #endregion

        #region Console Output methods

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

        public void UpdateGameInfo(string message)
        {
           _gameInfo.Message = message;
           _consoleOutputSource.SetCursorPosition(0, Size);
           _consoleOutputSource.Write(_gameInfo.ToString()); 
        }

        public void UpdateMessageLine()
        {
            _consoleOutputSource.SetCursorPosition(0, Size);
        }

        #endregion
    }
    // Допустим я хочу создать сингл-инстансный массив.
    // Мы же не пихаем сингл инстанс прямо в Array класс?
}
