namespace FirstArgs;

class Program
{
    static int _size = 3;
    static char[] _arr;

    static void Main(string[] args)
    {
        _size = args.Length > 0 ? Int32.Parse(args[0]) : 0;
        Console.WriteLine("The size is: " + _size);
        Initialize();
    }

    // Fill an array
    static void Initialize()
    {
        _arr = new char[_size * _size];
        Fill(_arr);
        Out(_arr);
    }

    //Fill an array with -
    static void Fill(char[] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            _arr[i] = '-';
        }
    }

    //Out an array
    static void Out(char[] arr)
    {
        for(int i = 0; i <  arr.Length; i++)
        {
            if(i != 0 && i % _size == 0)
            {
                System.Console.WriteLine();
            }
            Console.Write("{0} ", arr[i]);
        }
    }

    /*
     * Самое простое средство ввода и взаимодействия с элементарной программой:
     * чтение входного массива аргументов командной строки args
     * Читается args очень легко:
     * (1)         (2)               (3)                   (4)
     * var value = args.Length > 0 ? Int32.Parse(args[0]) : 3;
     * 
     * 1 - какой-нибудь наш тип
     * 2 - проверить что args не пустой
     * 3 - выпарсить в нужный тип
     * 4 - значение по-умолчанию если все пошло не по-плану
     * 
     */
}
