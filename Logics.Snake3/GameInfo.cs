using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Logics
{
    public interface IGameInfo
    {
        public string Message { get; set; }
    }

    public class BaseGameInfo : IGameInfo
    {
        private string _message = "";
        private IndexedArray _arraySource;
        public BaseGameInfo(IndexedArray arraySource)
        {
            _arraySource = arraySource;
        }
        public string Message 
        { 
            get => _message; 
            set
            {
                _message = value;
                _arraySource.UpdateGameInfo(this);
            }
        }
        public override string ToString() => Message;
    }

    public class GameInfo : BaseGameInfo 
    {

        private int _ticks;
        private int _length;
        private bool _gameStatus;
        IndexedArray _arr;

        public GameInfo(IndexedArray arr) : base(arr)
        {
            _arr = arr;
        }

        public int Ticks
        {
            get => _ticks;
            set
            {
                _ticks = value;
                _arr.UpdateGameInfo(this);
            }
        }

        public int Length
        {
            get => _length;
            set
            {
                _length = value;
                _arr.UpdateGameInfo(this);
            }
        }

        public bool GameStatus
        {
            get => _gameStatus;
            set
            {
                _gameStatus = value;
                _arr.UpdateGameInfo(this);
            }
        }


        public override string ToString()
        {
            return $"Length is: {Length}\nTicks is: {Ticks}" +
                $"\nGame is: {(_gameStatus ? "running" : "paused ")}";
        }
    }

}
