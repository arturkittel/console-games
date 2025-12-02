using Library.Logics;

namespace Library.ConsoleLauncher
{
    // Когда я буду использовать новые классы ConsoleWarp
    // Нужен будет новый приемик IConsoleManipulator
    // Куда нужно будет заправлять вывод (например в графический источник)
    public class ConsoleOutputSource : IOutputSource 
    {
       public void SetCursorPosition(int x, int y) 
       {
           Console.SetCursorPosition(x, y);
       }

       public void Write(char symbol)
       {
          Console.Write(symbol);
       }

       public void Write(string str)
       {
           Console.Write(str);
       }

       public void Clear()
       {
          Console.Clear();
       }
    }
}
