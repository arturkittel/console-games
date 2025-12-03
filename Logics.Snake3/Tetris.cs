namespace Library.Logics
{
    public class Tetris
    {
        private IInputSource _inputSource;
        private IOutputSource _outputSource;

        private IndexedArray _mainArray;


        private GameInfo _info;
        private GameStatus _status;

        public Tetris(IInputSource inputSource, IOutputSource outputSource)
        {
            _inputSource = inputSource;
            _outputSource = outputSource;
            _mainArray = new IndexedArray(14, '#', outputSource, fillRequired:true);
            _mainArray.InitializeGameinfo();
            Run();
        }        

        FigureItem _figureItem;

        public void Run()
        {
            _figureItem = new FigureItem(_mainArray, 0, 0, '@');
            while(GameMainCondition)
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
                Move();
                Sleep();
            }
        }

        private bool GameMainCondition => !IsGameOver && !_inputSource.EscapeKeyPressed;

        private bool IsGameOver => false;
        private bool IsPaused => _status == GameStatus.Paused;

        private void Pause()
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


        private void Move()
        {
           _figureItem.MoveDown(); 
        }

        private void Sleep() => Thread.Sleep(150);
    }

    public class FigureItem
    {
       private Point _point;
       private Char _content;

       private IndexedArray _arraySource;
       
       public FigureItem(IndexedArray arr, int x, int y, char content)
       {
           _arraySource = arr;
           _point = new Point() { X = x, Y = y };
           _content = content;
           _UpdateArraySource();
       }

       public void MoveDown()
       {
          var newY = _point.Y + 1;
          _arraySource.UpdateGameInfo(
                  $"point.Y is: {_point.Y}\n" + 
                  $"NewY is: {newY.ToString()}\n" +
                  $"Array Size is: {_arraySource.Size}");
          Thread.Sleep(50);
          // Если newY приравнялся к размеру массива
          // Значит мы вышли за его границу
          if(newY >= _arraySource.Size)
          {
              return;
          } 
          _ClearArraySource();
          _point.Y++;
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

    
    // 0. Template
    //
    // ############
    // ############
    // ############
    // ############
    // ############
    //
    // 1. Before corruption
    //
    // ############
    // ############
    // ############
    // ####@###-###
    // ##@@@@#---##
    //
    // 2. Become a state
    //
    // ############
    // ############
    // ############
    // ####@###@###
    // ##@@@@#@@@##
    //
    // Когда фигура достигает поля или уже занятого препятствия
    // фигура становится состоянием
}
