//namespace Snake1;


//// 1. Draw sized board
//// 2. Snake Draw

//public class Game
//{
//    private readonly static char _borderCharacter= '*';
//    private readonly static char _boardCharacter = '-';
//    private readonly static char _headChar = '@';
//    private readonly static char _tailChar = '+';


//    private readonly static int _size = 4;
//    private readonly int _borderWidth = 1;

//    private int _playerX = 0;
//    private int _playerY = 0;

//    private int _playerXTail = 0;
//    private int _playerYTail = 0;

//    private int _tailLength = 0;
    
//    private char[] _arr;

//    private MoveDirection _moveDirection;
//    private Border _border;

//    public static Game CreateGame(int speed)
//    {
//        return new Game(speed);
//    }

//    internal Game(int speed)
//    {
//        Initialize(speed);
//        Run();
//    }

//    internal void Initialize(int speed)
//    {
//        _border = new Border();
//        _border.Right = _size;
//        _border.Left = _borderWidth;
//        _border.Bottom = _size;
//        _border.Top = _borderWidth;

//        _moveDirection = MoveDirection.Right;

//        _playerX = _border.Left;
//        _playerY = _border.Top;
//        _playerXTail = _playerX;
//        _playerYTail = _playerY;
//        _arr = new char[_size * _size];

//        for(int i = 0; i < _size * _size; i++)
//        {
//            _arr[i] = 'x';
//        }
//    }


//    internal void Run()
//    {
//        DateTime lastMeasuredTime = DateTime.Now;
//        double desiredFrameTime = 1000.0 / 6.0;
//        ConsoleKey key = ConsoleKey.None; 

//        while (key != ConsoleKey.Escape)
//        {
//            while(Console.KeyAvailable)
//            {
//                key = Console.ReadKey(intercept: true).Key;
//                HandleDebugKeys(key);
//                _moveDirection = KeyToDirection(key);
//            }
//            if ((DateTime.Now - lastMeasuredTime).TotalMilliseconds >= desiredFrameTime)
//            {
//                MovePuppet(_moveDirection);
//                UpdateScreen();
//                //Do a game tick here
//                // ...
//                // ...
//                lastMeasuredTime = DateTime.Now;
//            }
//        }
//    }

//    private void GetGamingFieldChar()
//    {

//    }

//    private void HandleDebugKeys(ConsoleKey key)
//    {
//        if (key == ConsoleKey.A)
//        {
//            AddTail();
//        }
//    }

//    private void AddTail()
//    {
//        _tailLength++;
//    }

//    private void UpdateScreen()
//    {
//        Console.Clear();
//        int borderSize = _size + 2;
//        for(int i = 0; i < borderSize * borderSize; i++)
//        {
//            int x = ConsoleExtensions.GetXFrom(i, borderSize);
//            int y = ConsoleExtensions.GetYFrom(i, borderSize);
//            Console.SetCursorPosition(x, y);
//            if(!(y > 0 && y < borderSize - 1 && x > 0 && x < borderSize - 1))
//            {
//                Console.Write(_borderCharacter);
//            }
//        }
//        int startPositionIndex = 0;
//        int startX = ConsoleExtensions.GetXFrom(startPositionIndex, _size) + _borderWidth;
//        int startY = ConsoleExtensions.GetYFrom(startPositionIndex, _size) + _borderWidth;
//        int startIndex = ConsoleExtensions.GetIndex(startX, startY, _size);

//        for(int i = startX; i <= _size; i++)
//        {
//            for(int j = startY; j <= _size; j++)
//            {
//                Console.SetCursorPosition(i, j);
//                Console.Write(_boardCharacter);
//            }
//        }
//    }

//    private void MovePuppet(MoveDirection direction)
//    {
//        int speedX = 0;
//        int speedY = 0;

//        speedX = direction == MoveDirection.Right ? 1 : direction == MoveDirection.Left ? -1 : 0;
//        speedY = direction == MoveDirection.Down ? 1 : direction == MoveDirection.Up ? -1 : 0;

//        bool newXInsideBoard = _playerX + speedX <= _border.Right  && _playerX + speedX >= _border.Left;
//        bool newYInsideBoard = _playerY + speedY <= _border.Bottom && _playerY + speedY >= _border.Top;
//        bool isInsideBoard = newXInsideBoard && newYInsideBoard;

//        if (isInsideBoard)
//        {
//            _playerX += speedX;
//            _playerY += speedY;
//        }
//    }
//    private MoveDirection KeyToDirection(ConsoleKey key)
//    {
//        switch (key)
//        {
//            case ConsoleKey.RightArrow:
//                return MoveDirection.Right;
//            case ConsoleKey.LeftArrow:
//                return MoveDirection.Left;
//            case ConsoleKey.UpArrow:
//                return MoveDirection.Up;
//            case ConsoleKey.DownArrow:
//                return MoveDirection.Down;
//            default:
//                return MoveDirection.Right;
//        }
//    }
//}

//internal struct Border
//{
//    public int Right;
//    public int Left;
//    public int Bottom;
//    public int Top;
//}

//enum MoveDirection
//{
//    Left,
//    Right,
//    Up,
//    Down 
//}

//internal static class ConsoleExtensions
//{

//    internal static int GetIndex(int x, int y, int depth)
//    {
//        return x + depth * y;
//    }

//    internal static int GetXFrom(int index, int depth)
//    {
//        return index % depth; 
//    }

//    internal static int GetYFrom(int index, int depth)
//    {
//        return index / depth;
//    }

//}



///*
// * ConsoleKey.<arrow> to MoveDirection.<direction> - есть в библиотеке .NET
// * специальные методы перевода из одного типа в другой
// * без использования свитчей?
// */

///*
// * 2. Snake Draw
// * Позиции змеи уже заняты, нет смысла каждый раз их перерисовывать
// * при изменении положения головы.
// * Грубо говоря, каждый кусок змеи - это ленивый кусок камня
// * Который мы уничтожаем каждый игровой ход (тик)
// * */

///*
// * На каждый ход змеюки:
// * нарисовать новый пиксель головы
// * Старый пиксель головы заменить брюхом.
// * Хвост - уничтожить (если это не голова)
// */
///*
// * Установить Курсор - новая позиция головы; зарисовать ГОЛОВА.
// * Установить Курсор - старая позиция головы; зарисовать ТЕЛО. 
// * Установить Курсор - старая позиция хвоста; зарисовать КЛЕТКА.
// */



//// Old
//// Наркомания с таплами
//    //private Tuple<int, int> GetNextHeadCoord(Tuple<int, int> headCoord)
//    //{
//    //    switch(_moveDir)
//    //    {
//    //        case MoveDirection.Left:
//    //            return new(headCoord.Item1 - 1, headCoord.Item1);
//    //        case MoveDirection.Right:
//    //            return new(headCoord.Item1 + 1, headCoord.Item1);
//    //        case MoveDirection.Up:
//    //            return new(headCoord.Item1, headCoord.Item1 + 1);
//    //        case MoveDirection.Down:
//    //            return new(headCoord.Item1, headCoord.Item1 - 1);
//    //    }
//    //    return headCoord;
//    //}






//// Old version of UpdateScreen method for Game class
//// for drawing a board

//    //private void UpdateScreen()
//    //{
//    //    Console.Clear();
//    //    ConsoleWriteVerticalLine();
//    //    for(int i = 0; i < _arr.Length; i++)
//    //    {
//    //        if(i != 0 && i % _size == 0)
//    //        {
//    //            Console.WriteLine();
//    //        }

//    //        if(i % _size == 0)
//    //            Console.Write(_boardCharacter);

//    //        Console.Write(_arr[i]);

//    //        if(i % _size == _size - 1) 
//    //            Console.Write(_boardCharacter);
//    //    }
//    //    Console.WriteLine();
//    //    ConsoleWriteVerticalLine();

//    //}

//    //private void ConsoleWriteVerticalLine()
//    //{
//    //    for(int i = 0; i < (_arr.Length / _size) + 2; i++)
//    //    //for(int i = 0; i < 4; i++)
//    //    {
//    //       Console.Write(_boardCharacter); 
//    //    }
//    //    Console.WriteLine();
//    //}
