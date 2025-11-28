namespace Library.ConsoleView;

public class Snake1 
{
    public static Snake1 CreateGame() => new Snake1();


    private readonly static int SIZE = 10;
    private readonly int D = 1;
    private char[] GAME;
    private Node SNAKE;
    private MoveDirection _moveDirection;

    internal Snake1()
    {
        Initialize();
        Run();
    }
    internal void Initialize()
    {
        _moveDirection = MoveDirection.Right;

        InitializeArr();

        SNAKE = new Node();

        SNAKE.X = 0;
        SNAKE.Y = 0;
        SetContent(SNAKE.X, SNAKE.Y, CharacterLibrary.HeadCharacter);

        SetContent(2, 2, CharacterLibrary.FoodCharacter);
    }
    private void InitializeArr()
    {
        GAME = new char[SIZE * SIZE];
        for(int X = 0; X < SIZE; X++)
        {
            for(int Y = 0; Y < SIZE; Y++)
            {
                PutIndexedPoint(X, Y, CharacterLibrary.BoardCharacter);
            }
        }
    }
    private void PutIndexedPoint(int X, int Y, char character)
    {
        int index = IndexExtensions.GetIndex(X, Y, SIZE);
        GAME[index] = character;
    }
    internal void Run()
    {
        DateTime lastMeasuredTime = DateTime.Now;
        double desiredFrameTime = 1000.0 / 6.0;
        ConsoleKey key = ConsoleKey.None; 

        while (key != ConsoleKey.Escape)
        {
            while(Console.KeyAvailable)
            {
                key = Console.ReadKey(intercept: true).Key;
                _moveDirection = KeyToDirection(key);
            }
            if ((DateTime.Now - lastMeasuredTime).TotalMilliseconds >= desiredFrameTime)
            {
                MovePuppet(_moveDirection);
                UpdateScreen();
                lastMeasuredTime = DateTime.Now;
            }
        }
    }
    private void UpdateScreen()
    {
        DrawBorder();
        DrawBoard(SIZE);
    }
    private void DrawBorder()
    {
        Console.Clear();
        int borderSize = SIZE + 2;
        for(int i = 0; i < borderSize * borderSize; i++)
        {
            int x = IndexExtensions.GetXFrom(i, borderSize);
            int y = IndexExtensions.GetYFrom(i, borderSize);
            Console.SetCursorPosition(x, y);
            if(!(y > 0 && y < borderSize - 1 && x > 0 && x < borderSize - 1))
            {
                Console.Write(CharacterLibrary.BorderCharacter);
            }
        }
    }
    private void DrawBoard(int size)
    { 
        for(int X = 0; X < size; X++)
        {
            for(int Y = 0; Y < size; Y++)
            {
                DrawIndexedPoint(X, Y, size, D, GAME);
            }
        }
    }
    private void DrawIndexedPoint(int x, int y, int size, int d, char[] arr)
    {
        int index = IndexExtensions.GetIndex(x, y, size);
        DrawPointToConsole(x, y, d, arr[index]);
    }
    private void DrawPointToConsole(int GX, int GY, int d, char content)
    {
        int x = GX + d;
        int y = GY + d;
        Console.SetCursorPosition(x, y);
        Console.Write(content);
    }
    private void MovePuppet(MoveDirection direction)
    {
        int speedX = 0;
        int speedY = 0;

        speedX = direction == MoveDirection.Right ? 1 : direction == MoveDirection.Left ? -1 : 0;
        speedY = direction == MoveDirection.Down ? 1 : direction == MoveDirection.Up ? -1 : 0;

        bool newXInsideBoard = SNAKE.X + speedX < SIZE && SNAKE.X + speedX >= 0;
        bool newYInsideBoard = SNAKE.Y + speedY < SIZE && SNAKE.Y + speedY >= 0;
        bool isInsideBoard = newXInsideBoard && newYInsideBoard;

        if (isInsideBoard)
        {
            int newX = SNAKE.X + speedX;
            int newY = SNAKE.Y + speedY;

            if(GetContent(newX, newY) == CharacterLibrary.FoodCharacter)
            {
                AddHead(newX, newY);
            }
            else
            {
                UpdateSnake(newX, newY);
            }
        }
    }
    private void AddHead(int newX, int newY)
    {
        Node newHead = new Node();
        newHead.X = newX;
        newHead.Y = newY;
        newHead.Next = SNAKE;
        SNAKE = newHead;

        SetContent(SNAKE.X, SNAKE.Y, CharacterLibrary.HeadCharacter);
        SetContent(SNAKE.Next.X, SNAKE.Next.Y, CharacterLibrary.TailCharacter);
    }
    private void UpdateSnake(int newx, int newy)
    {
        if(SNAKE.Next == null)
        {
            SetContent(SNAKE.X, SNAKE.Y, CharacterLibrary.BoardCharacter);
            SNAKE.X = newx;
            SNAKE.Y = newy; 
            SetContent(SNAKE.X, SNAKE.Y, CharacterLibrary.HeadCharacter);
        }
        else
        {
            Node top = SNAKE;
            int tmp1X = SNAKE.X;
            int tmp1Y = SNAKE.Y;

            SetContent(top.X, top.Y, CharacterLibrary.BoardCharacter);
            top.X = newx;
            top.Y = newy;
            SetContent(top.X, top.Y, CharacterLibrary.HeadCharacter);

            int tmp2X;
            int tmp2Y;

            top = top.Next;
            while(top.Next != null)
            {
                tmp2X = top.X;
                tmp2Y = top.Y;

                SetContent(top.X, top.Y, CharacterLibrary.BoardCharacter);
                top.X = tmp1X;
                top.Y = tmp1Y;
                SetContent(top.X, top.Y, CharacterLibrary.TailCharacter);

                tmp1X = tmp2X;
                tmp1Y = tmp2Y;
                
                top = top.Next;
            }
            SetContent(top.X, top.Y, CharacterLibrary.BoardCharacter);
            top.X = tmp1X;
            top.Y = tmp1Y;
            SetContent(top.X, top.Y, CharacterLibrary.TailCharacter);
        }
    }
    private char GetContent(int x, int y)
    {
        int index = IndexExtensions.GetIndex(x, y, SIZE);
        return GAME[index];
    }
    private void SetContent(int x, int y, char puppet)
    {
        int index = IndexExtensions.GetIndex(x, y, SIZE);
        GAME[index] = puppet;
    }
    private MoveDirection KeyToDirection(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.RightArrow:
                return MoveDirection.Right;
            case ConsoleKey.LeftArrow:
                return MoveDirection.Left;
            case ConsoleKey.UpArrow:
                return MoveDirection.Up;
            case ConsoleKey.DownArrow:
                return MoveDirection.Down;
            default:
                return MoveDirection.Right;
        }
    }
}
enum MoveDirection
{
    Left,
    Right,
    Up,
    Down 
}
public class Node
{
    public int X;
    public int Y;
    public Node Next;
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
public class CharacterLibrary
{
    public static char BorderCharacter => '*';
    public static char BoardCharacter => '-';
    public static char HeadCharacter => '@';
    public static char TailCharacter => '+';
    public static char FoodCharacter => '&';
}

#region commentary

// Array is already filled here, we just out it
// This is the common way to do things:
// Go through array with X and Y (not like stupid X calculated on the knee)
// (about DrawBoard(int size)


/*
 * ConsoleKey.<arrow> to MoveDirection.<direction> - есть в библиотеке .NET
 * специальные методы перевода из одного типа в другой
 * без использования свитчей?
 */

/*
 * 2. Snake Draw
 * Позиции змеи уже заняты, нет смысла каждый раз их перерисовывать
 * при изменении положения головы.
 * Грубо говоря, каждый кусок змеи - это ленивый кусок камня
 * Который мы уничтожаем каждый игровой ход (тик)
 * */

/*
 * На каждый ход змеюки:
 * нарисовать новый пиксель головы
 * Старый пиксель головы заменить брюхом.
 * Хвост - уничтожить (если это не голова)
 */
/*
 * Установить Курсор - новая позиция головы; зарисовать ГОЛОВА.
 * Установить Курсор - старая позиция головы; зарисовать ТЕЛО. 
 * Установить Курсор - старая позиция хвоста; зарисовать КЛЕТКА.
 */



// Old
// Наркомания с таплами
//private Tuple<int, int> GetNextHeadCoord(Tuple<int, int> headCoord)
//{
//    switch(_moveDir)
//    {
//        case MoveDirection.Left:
//            return new(headCoord.Item1 - 1, headCoord.Item1);
//        case MoveDirection.Right:
//            return new(headCoord.Item1 + 1, headCoord.Item1);
//        case MoveDirection.Up:
//            return new(headCoord.Item1, headCoord.Item1 + 1);
//        case MoveDirection.Down:
//            return new(headCoord.Item1, headCoord.Item1 - 1);
//    }
//    return headCoord;
//}






// Old version of UpdateScreen method for Game class
// for drawing a board

//private void UpdateScreen()
//{
//    Console.Clear();
//    ConsoleWriteVerticalLine();
//    for(int i = 0; i < _arr.Length; i++)
//    {
//        if(i != 0 && i %  == 0)
//        {
//            Console.WriteLine();
//        }

//        if(i % SIZE == 0)
//            Console.Write(_boardCharacter);

//        Console.Write(_arr[i]);

//        if(i % SIZE == SIZE - 1) 
//            Console.Write(_boardCharacter);
//    }
//    Console.WriteLine();
//    ConsoleWriteVerticalLine();

//}

//private void ConsoleWriteVerticalLine()
//{
//    for(int i = 0; i < (_arr.Length / _size) + 2; i++)
//    //for(int i = 0; i < 4; i++)
//    {
//       Console.Write(_boardCharacter); 
//    }
//    Console.WriteLine();
//}

//GAME[3] = 'L';
//GAME[9] = 'O';
// Больше так не делаю - это плохой подход
//for(int i = 0; i < SIZE * SIZE; i++)
//{
//    GAME[i] = '-';
//}


/*
 * @###
 * 
 * #@##
 * 
 * ##@#
 * 
 * =@##
 * #=@#
 * ##=@
 *
 * START
 * @###
 * Head: 0,0
 * Tail: 0,0
 *
 * HEAD MOVE TO NEW POSITION
 * @@##
 * Head: 1,0
 * 
 * REDRAW LAST HEAD POSITION  WITH TAIL
 * =@##
 * OldHead: 0,0
 *
 * REDRAW LAST TAIL POSITION WITH BOARD
 * #@##
 * Head: 1,0
 * 
 * 
 * #@##
 * 
 */


/*
 * @'###
 * @'@##
 * ='@##
 * #@'##
 */



/*
 * Змея делает перемещение в выбранном направлении
 * Поместить змею на новую позицию.
 * Если змея сожрала еду, то!
 *      Добавить новую ноду с новыми координатами бошки (newX, newY)
 *      Новой ноде в Next установить текущую бошку (top)
 *      Топ сделать новой нодой (top <- NewHead) 
 * Если змея не сожрала еду <Просто подвигалась>, то!
 *      Присвоить координате бошки новую координату.
 *      Каждой Next присвоить координату Current.
 */

#endregion
