namespace Library.Logics
{

#region Game

    public class Tetris
    {
        private GameInfo _info;

        private GameStatus _status;
        protected IInputSource _inputSource;
        protected IOutputSource _outputSource;
        
        protected IndexedArray _indexedArray;

        public Tetris(IInputSource input, IOutputSource output)
        {
            _inputSource = input;
            _outputSource = output;
            
            _indexedArray = new IndexedArray(24, '@', output);
            _indexedArray.SetPointValue(0, 0, 'x');
            
            Run();
        }

        protected void Run()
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

        protected bool GameMainCondition => true;

        protected void HandleInput()
        {
            if (_inputSource.RightKeyPressed)
            {
                //MoveRight();
            }
            if (_inputSource.LeftKeyPressed)
            {
                //MoveLeft();
            }
            if (_inputSource.DownKeyPressed)
            {
                MoveDown();
            }
        }

        protected virtual void Sleep() => Thread.Sleep(150);
        protected bool IsPaused => _status == GameStatus.Paused;

        protected bool IsGameOver
        {
            get
            {
                return false;
            }
        }

        protected void Pause()
        {
            if (_status == GameStatus.Running)
            {
                _status = GameStatus.Paused;
                _info.GameStatus = false;
            }
            else if (_status == GameStatus.Paused)
            {
                _status = GameStatus.Running;
                _info.GameStatus = true;
            }
        }

        protected void Move()
        {
            MoveDown();
        }

        private void MoveDown()
        {

        }
    }

#endregion

#region FigureItem

    public class FigureItem
    {
        private Point[] _pointsArr;
        private Point[] _pointsArr1;
        private IndexedArray _arraySource;


        public FigureItem(int x, int y, IndexedArray array)
        {
            _arraySource = array;
            // По аналогии с Application.MainWindow 
            // Game то у нас всегда один
            _UpdateArraySource();
        }

        public FigureItem(List<Point> points, IndexedArray array)
        {
            _arraySource = array;
            _pointsArr = new Point[16];
        }

        public List<Point> RotateFigure(List<Point> points, Point origin)
        {
            var rotatedPoints = new List<Point>();
            for(int i = 0; i < rotatedPoints.Count; i++)
            { 
                int x0 = points[i].X - origin.X;
                int y0 = points[i].Y - origin.Y;

                int xt = x0 * (int)Math.Cos(90) - y0 * (int)Math.Sin(90);
                int yt = x0 * (int)Math.Sin(90) + y0 * (int)Math.Cos(90);

                xt = xt + origin.X;
                yt = yt + origin.Y;

                rotatedPoints.Add(new Point(xt, yt));
            }
            return rotatedPoints;
        }

        // Остальные по аналогии


        public void MoveDown()
        {
            _ClearArraySource();
            // ++
            _UpdateArraySource();

        }

        private void _ClearArraySource()
        {
            //_arraySource.SetPointValue(_point.X, _point.Y, CharacterContent.Field.Character);
        }

        private void _UpdateArraySource()
        {
            //_arraySource.SetPointValue(_point.X, _point.Y, _content);
        }

    }

#endregion

    #region комментарии

    // 1.
    //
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
    //
    //
    //
    // 2. 
    // Я хочу создавать FigureItem не через (IndexedArray, Int32, Int32)
    // А через (Int32, Int32)
    // IndexedArray должен 'подразумеваться' самое собой
    // Откуда извлекать ему ArraySource???
    // 
    // Статический инстанс

    // 3.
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
    // 5.
    //          _arraySource.UpdateGameInfo(
    //                  $"point.Y is: {_point.Y}\n" + 
    //                  $"NewY is: {newY.ToString()}\n" +
    //                  $"Array Size is: {_arraySource.Size}");
    // Если newY приравнялся к размеру массива
    // Значит мы вышли за его границу

    // 6.
    // FigureItem должен создаваться без передачи MainArray
    // Как само собой разумеющееся
    // new FigureItem(0, 0);
    // 
    // 7.
    /*
     *  @           @ 
     *  @           @
     *  @           @
     *  @   @@@@    @
     *  
     * 
     * 
     *           @ 
     *  @@@      @      @ 
     *    @     @@      @@@
     * 
     */
    #endregion
}
