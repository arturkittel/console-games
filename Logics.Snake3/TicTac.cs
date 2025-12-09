namespace Library.Logics
{
    public class TicTac
    {
        private int _size = 3;
        private char _PlayerNULL => _inputBase[0];
        private IndexedArray _indexedArray;
        private char[] _inputBase = new char[] {'-', 'x', 'o'};
        private int _currentInput = 0;
        private char _CurrentInputBase => _inputBase[_currentInput];
        private IInputSource _inputSource;
        private IOutputSource _outputSource;
        private IGameInfo _info;
        public TicTac(IInputSource inputSource, IOutputSource outputSource)
        {
            _inputSource = inputSource;
            _outputSource = outputSource;
            _indexedArray = new IndexedArray(_size, _PlayerNULL, _outputSource, fillRequired:true);
            _info = new BaseGameInfo(_indexedArray);
            NextInputBase();

            Run();
        }

        public void Run()
        {
            string line = "";
            int x, y;
            while(CheckInputPrompt(out line))
            {
                _info.Message = "lines is: " + line;
                if(!ParseLine(line, out x, out y))
                {
                    _info.Message = "Bad input";
                    continue;
                }
                
                if(x >= _size || y >= _size || y < 0 || x < 0)
                {
                    _info.Message = $"Input is not valid, values should be inside {3} square";
                    continue;
                }

                if(!MakeAPick(x, y, _CurrentInputBase))
                {
                    _info.Message = "This pick is ordered";
                    continue;
                }

                if(CheckWinCondition())
                {
                    _info.Message = $"Winnner is: {_inputBase[_currentInput]} ";
                    return;
                }
                if(CheckNoEmptyCellsCondition())
                {
                    _info.Message = $"No winner";
                    return;
                }

                NextInputBase();
            }
        }
        public void NextInputBase()
        {
            _currentInput++;
            if(_currentInput>= _inputBase.Length)
            {
                _currentInput = 1;
            }
        }
    #region String input methods
        private bool CheckInputPrompt(out string line)
        {
            _indexedArray.UpdateMessageLine();
            line = "";
            line = _inputSource.ReadLine();
            return line != "exit" && line != ":q" && line != ":q!" && line != "q";
        }
        private bool ParseLine(string line, out int x, out int y)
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


        private bool MakeAPick(int x, int y, char item)
        {
            var cellItem = _indexedArray.GetPointValue(x, y);
            if(cellItem == _PlayerNULL)
            {
                _indexedArray.SetPointValue(x, y, item);
                return true;
            }
            return false;
        }

        /*          n 
             * 0 1 2
             * 3 4 5
             * 6 7 8
         *   n 
         */

    #region Check Conditions 

        private bool CheckNoEmptyCellsCondition()
        {
            for(int i = 0; i < _indexedArray.Size; i++)
            {
                if(_indexedArray[i] == _PlayerNULL)
                { 
                    return false;        // there is still an '-' cell!
                }
            }
            return true;
        }

        private bool CheckWinCondition()
        {
           bool win;
           for(int x = 0; x < _size; x++)
           {
                win = CheckVerticalLineWinCondition(x);
                if(win)
                {
                    return true;
                }
           }
            
           for(int y = 0; y < _size; y++)
           {
                win = CheckHorizontalLineWinCondition(y);
                if(win)
                {
                    return true;
                }
           }

           return CheckDiagonalWinCondition();
        }

        private bool CheckVerticalLineWinCondition(int x)
        {
            if(_indexedArray.GetPointValue(x, 0) == _PlayerNULL)
            {
                return false;
            }

            bool result = true;
            for(int y = 1; y < _size; y++)
            {
                result &= _indexedArray.GetPointValue(x, 0) == _indexedArray.GetPointValue(x, y);
            }
            return result;
        }
        
        private bool CheckHorizontalLineWinCondition(int y)
        {
            if(_indexedArray.GetPointValue(0, y) == _PlayerNULL)
            {
                return false;
            }

            bool result = true;
            for(int x = 1; x < _size; x++)
            {
                result &= _indexedArray.GetPointValue(0, y) == _indexedArray.GetPointValue(x, y);
            }
            return result;
        }

        private bool CheckDiagonalWinCondition()
        {
            if(_indexedArray.GetPointValue(0, 0) == _PlayerNULL)
            {
                return false;
            }
            bool result = true; // req: n=m
            for(int i = 1; i < _size; i++)
            {
                result &= _indexedArray.GetPointValue(0, 0) == _indexedArray.GetPointValue(i, i);
            }
            if(result)
            {
                return true;
            }
            if(_indexedArray.GetPointValue(_size - 1, 0) == _PlayerNULL)
            { 
                return false;
            }
            result = true;
            for(int i = 1; i < _size; i++)
            {
                result &= _indexedArray.GetPointValue(_size - 1, 0) == _indexedArray.GetPointValue(_size - 1 - i, i);
            }
            if(result)
            {
                return true;
            }

            return false;
        }

    #endregion

    }
}
