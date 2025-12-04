namespace Library.Logics
{
    public class Tetris : Game 
    {
        private GameInfo _info;
        private GameStatus _status;

        public Tetris(IInputSource input, IOutputSource output) : base(input, output)
        {
            Run();
        }

        public override void InitializeIndexedArray()
        {
            _indexedArray = new IndexedArray(24, '#', _outputSource, fillRequired:true);
            _indexedArray.InitializeGameinfo();
        }

        FigureItem _figureItem;

        public override void Run()
        {
            // FigureItem должен создаваться без передачи MainArray
            // Как само собой разумеющееся
            // new FigureItem(0, 0);

            _figureItem = new FigureItem(0, 0);
            base.Run();
        }

        protected override void HandleInput()
        {
            if(_inputSource.RightKeyPressed)
            {
                MoveRight();
            }
            if(_inputSource.LeftKeyPressed)
            {
                MoveLeft();
            }
            if(_inputSource.DownKeyPressed)
            {
                MoveDown();
            }
        }


        protected override bool IsGameOver
        {
            get
            {
                return false;
            }
        }

        protected override void Pause()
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

        protected override void Move()
        {
            MoveDown();
        }

        private void MoveRight()
        {
            _figureItem.MoveRight();
        }

        private void MoveLeft()
        {
            _figureItem.MoveLeft();
        }

        private void MoveDown()
        {
            _figureItem.MoveDown();
        }
    }


    public class FigureItem
    {
       private Point _point;
       private Char _content;
       private IndexedArray _arraySource;

       // Я хочу создавать FigureItem не через (IndexedArray, Int32, Int32)
       // А через (Int32, Int32)
       // IndexedArray должен 'подразумеваться' самое собой
       // Откуда извлекать ему ArraySource???
       // 
       // Статический инстанс
       public FigureItem(int x, int y)
       {
           _arraySource = Game.MainGame.Array;
           // По аналогии с Application.MainWindow 
           // Game то у нас всегда один
           _point = new Point() { X = x, Y = y };
           _content = '@';
           _UpdateArraySource();
       }

       public void MoveDown()
       {
          // При перемещении вправо должна быть проверка
          // до крайнего элемента справа у фигуры.
          // Если крайняя фигура справа позволяет перемещение
          // То можно двигаться вправо
          // ####@####   
          // ###@@@###
          /*
           * |--0---|
           * |--@@--|
           * |1-@@-3|
           * |@@@@@@|
           * |@@@@@@|
           * |--2---|
           * 
           *
           *
           * 0 --> 2 --> 3
           * 
           *  @  
           * @@@ 
           * 
           * 
           *
           * @ |
           *   |
           *   v
           * @ --->  @ ---> #  'check empty space here'
           */


            
          var newY = _point.Y + 1;
//          _arraySource.UpdateGameInfo(
//                  $"point.Y is: {_point.Y}\n" + 
//                  $"NewY is: {newY.ToString()}\n" +
//                  $"Array Size is: {_arraySource.Size}");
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

       public void MoveRight()
       {
          var newX = _point.X + 1;
          if(newX >= _arraySource.Size)
          {
              return;
          }
          _ClearArraySource();
          _point.X++;
          _UpdateArraySource();
       }

       public void MoveLeft()
       {
          var newX = _point.X - 1;
          if(newX < 0)
          {
              return;
          }
          _ClearArraySource();
          _point.X--;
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
