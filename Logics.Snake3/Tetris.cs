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
            _indexedArray = new IndexedArray(24, '#', _outputSource, fillRequired: true);
            _indexedArray.InitializeGameinfo();
        }

        public override void Run()
        {
            // Create figure here ...
            base.Run();
        }

        protected override void HandleInput()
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


        protected override bool IsGameOver
        {
            get
            {
                return false;
            }
        }

        protected override void Pause()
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

        protected override void Move()
        {
            MoveDown();
        }

        private void MoveDown()
        {
            _figureItem.MoveDown();
            var pos = _figureItem.CheckRightPosition();
            _indexedArray.UpdateGameInfo("pos is : " + pos);
        }
    }


    public class FigureItem
    {

        private static readonly List<Point> FigureIV = new List<Point>()
        {
            new Point(0,0),
            new Point(0,1),
            new Point(0,2),
            new Point(0,3)
        };
        
        public static FigureItem CreateFigureI
        {
            get => new FigureItem(FigureIV);
        }

        private Point[] _pointsArr;
        private IndexedArray _arraySource;

        public FigureItem(int x, int y)
        {
            _arraySource = Game.MainGame.Array;
            // По аналогии с Application.MainWindow 
            // Game то у нас всегда один
            _UpdateArraySource();
        }

        public FigureItem(List<Point> points)
        {
            _arraySource = Game.MainGame.Array;
            _pointsArr = new Point[16];
        }

        public List<Point> RotateFigure(List<Point> points, Point origin){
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
            var maxYIndex= 0;

            for(int i = 1; i < _pointsArr.Length; i++)
            {
                if (_pointsArr[i].Y > maxYIndex)
                {
                    maxYIndex = i;
                }
            }

            if ((_points[i] + 1) >= _arraySource.Size)
            {

            }

            for(int i = 0; i < _pointsArr.Length; i++)
            {
                Point point = _pointsArr[i];
                point.Y += 1;
            }
            var newY = _point.Y + 1;
            if (newY >= _arraySource.Size)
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
            if (newX >= _arraySource.Size)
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
            if (newX < 0)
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
