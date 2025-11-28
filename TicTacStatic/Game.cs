namespace Library.ConsoleView;

public static class TicTacStatic 
{
    static int SIZE = 3;
    static readonly char PlayerNULL = '-';

    static bool _isRunning = false;

    static char[] _arr = new char[9];
    static char[] _inputBase = new char[] {'-', 'x', 'o'};
    static int _currentInput = 0;

    static char CurrentInputBase => _inputBase[_currentInput];

    public static void Launch()
    {
        Initialize();
        Run();
    }

    static void Initialize()
    {
        Fill(_arr);
        NextInputBase(); 
        Out(_arr, SIZE);
    }

    static void Run()
    {
        _isRunning = true;

        string line = "";
        int x, y;
        while(CheckInputPrompt(out line))
        {
            Console.WriteLine("line is: " + line);
            if(!ParseLine(line, out x, out y))
            {
                Console.WriteLine("Bad input"); 
                continue;
            }
            
            if(x >= SIZE || y >= SIZE || y < 0 || x < 0)
            {
                Console.WriteLine($"Input is not valid, values should be insde {3} square");
                continue;
            }

            if(!Pick(x, y, CurrentInputBase))
            {
                Console.WriteLine("This pick is ordered");
                continue;
            }
            Out(_arr, SIZE);

            if(CheckWinCondition())
            {
                Console.WriteLine($"Winnner is: {_inputBase[_currentInput]} ");
                return;
            }
            if(CheckNoEmptyCellsCondition())
            {
                Console.WriteLine("No winner");
                return;
            }

            NextInputBase();
        }
    }

    static void NextInputBase()
    {
        _currentInput++;
        if(_currentInput>= _inputBase.Length)
        {
            _currentInput = 1;
        }
    }

#region String input methods
    static bool CheckInputPrompt(out string line)
    {
        line = Console.ReadLine();
        return line != "exit" && line != ":q" && line != ":q!" && line != "q";
    }

    static bool ParseLine(string line, out int x, out int y)
    {
        string[] subs = line.Split(',');

        if(subs.Length != 2)
        {
            x = -1; y = -1;
            return false;
        }

        if(Int32.TryParse(subs[0], out x))
        {

        }
        if(Int32.TryParse(subs[1], out y))
        {

        }
        return true;
    }
#endregion


    static bool Pick(int x, int y, char item)
    {
        int index = GetIndex(x, y, SIZE);
        if(_arr[index] == _inputBase[0])
        {
            _arr[index] = item;
            return true;
        }
        return false;
    }

    static void Fill(char[] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            arr[i] = '-';
        }
    }

    static void Out(char[] arr, int dim)
    {
        System.Console.WriteLine();
        for(int i = 0; i < arr.Length; i++)
        {
            if(i != 0 && i % dim == 0)
            {
                System.Console.WriteLine();
            }
            System.Console.Write(arr[i] + " ");
        }
        System.Console.WriteLine();
    }

    /*          n 
         * 0 1 2
         * 3 4 5
         * 6 7 8
     *   n 
     */

#region From(to) index methods 

    static int GetIndex(int x, int y, int depth)
    {
        return x + depth * y;
    }

    static int GetXFrom(int index)
    {
        return index / SIZE; 
    }

    static int GetYFrom(int index)
    {
        return index % SIZE;
    }

#endregion


#region Check Conditions 

    private static bool CheckNoEmptyCellsCondition()
    {
        for(int i = 0; i < _arr.Length; i++)
        {
            if(_arr[i] == PlayerNULL)
            { 
                return false;        // there is still an '-' cell!
            }
        }
        return true;
    }

    private static bool CheckWinCondition()
    {
       bool win;
       for(int x = 0; x < SIZE; x++)
       {
            win = CheckVerticalLineWinCondition(x);
            if(win)
            {
                return true;
            }
       }
        
       for(int y = 0; y < SIZE; y++)
       {
            win = CheckHorizontalLineWinCondition(y);
            if(win)
            {
                return true;
            }
       }

       return CheckDiagonalWinCondition();
    }

    private static bool CheckVerticalLineWinCondition(int x)
    {
        int index = GetIndex(x, 0, SIZE);
        if(_arr[index] == PlayerNULL)
        {
            return false;
        }

        bool result = true;
        for(int y = 1; y < SIZE; y++)
        {  
            result &= _arr[GetIndex(x, 0, SIZE)] == _arr[GetIndex(x, y, SIZE)];
        }
        return result;
    }
    
    private static bool CheckHorizontalLineWinCondition(int y)
    {
        int index = GetIndex(0, y, SIZE);
        if(_arr[index] == PlayerNULL)
        {
            return false;
        }

        bool result = true;
        for(int x = 1; x < SIZE; x++)
        {  
            result &= _arr[GetIndex(0, y, SIZE)] == _arr[GetIndex(x, y, SIZE)];
        }
        return result;
    }

    private static bool CheckDiagonalWinCondition()
    {
        int index = GetIndex(0, 0, SIZE);
        if(_arr[index] == PlayerNULL)
        {
            return false;
        }
        bool result = true; // req: n=m
        for(int i = 1; i < SIZE; i++)
        {
            result &= _arr[GetIndex(0, 0, SIZE)] == _arr[GetIndex(i, i, SIZE)];
        }
        if(result)
        {
            return true;
        }
        index = GetIndex(SIZE - 1, 0, SIZE);
        if(_arr[index] == PlayerNULL)
        {
            return false;
        }
        result = true;
        for(int i = 1; i < SIZE; i++)
        { 
            result &= _arr[GetIndex(SIZE - 1, 0, SIZE)] == _arr[GetIndex(SIZE - 1 - i, i, SIZE)];
        }
        if(result)
        {
            return true;
        }

        return false;
    }

#endregion

}
