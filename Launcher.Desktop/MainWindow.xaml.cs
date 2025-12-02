using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Library.Logics;

namespace Library.PcView
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void KeyEvent(object sender, KeyEventArgs e)
        {
            game.PerformKey(e.Key);
        }
    }
    
    public class CustomPanel : Panel 
    {
        //-------------------------------------------------------------------
        //
        //  Constructors
        //
        //-------------------------------------------------------------------

        #region Constructors
        
        /// <summary>
        /// Default constructor.
        /// </summary>
        public CustomPanel()
            : base()
        {
        }

        #endregion Constructors

        //-------------------------------------------------------------------
        //
        //  Public Methods 
        //
        //-------------------------------------------------------------------
            #region Public Methods

            public void PerformKey(System.Windows.Input.Key windowsKey)
            {
               if(windowsKey == Key.J || windowsKey == Key.K || windowsKey == Key.H || windowsKey == Key.L)
               {
                   var currentDirection = Direction.Right; 

                   System.ConsoleKey key = FromWindowsToConsole(windowsKey);
                    
                   // Get direction from key
                   var newDirection = SnakeGame.KeyToDirection(key, currentDirection);
                   // currentDirection = GameRules.ChangeDirection(currentDirection, newDirection);
                    
                   // Move snake in direction
                   // Rules is already initialized here...
                   _game.MoveSnake(key);
                   // RK: Why to use static MoveSnake whenever you can use non static? 

                   MessageBox.Show(_snake.Head.Position.ToString());
               }
            }

            private System.ConsoleKey FromWindowsToConsole(System.Windows.Input.Key windowsKey)
            {
               switch(windowsKey)
               {
                   case System.Windows.Input.Key.J:
                       return System.ConsoleKey.J;
                   case System.Windows.Input.Key.K:
                       return System.ConsoleKey.K;
                   case System.Windows.Input.Key.H:
                       return System.ConsoleKey.H;
                   case System.Windows.Input.Key.L:
                       return System.ConsoleKey.L;
                   default:
                       return System.ConsoleKey.L;
               } 
            }


            #endregion

        //-------------------------------------------------------------------
        //
        //  Public Properties
        //
        //-------------------------------------------------------------------

        #region Public Properties

        /// <summary>
        /// Specifies the number of columns in the grid
        /// A value of 0 indicates that the column count should be dynamically 
        /// computed based on the number of rows (if specified) and the 
        /// number of non-collapsed children in the grid
        /// </summary>
        public int Columns
        {
            get { return (int)GetValue(ColumnsProperty); }
            set { SetValue(ColumnsProperty, value); }
        }

        /// <summary>
        /// DependencyProperty for <see cref="Columns" /> property.
        /// </summary>
        public static readonly DependencyProperty ColumnsProperty =
                DependencyProperty.Register(
                        "Columns",
                        typeof(int),
                        typeof(CustomPanel),
                        new FrameworkPropertyMetadata(
                                (int)0,
                                FrameworkPropertyMetadataOptions.AffectsMeasure),
                        new ValidateValueCallback(ValidateColumns));

        private static bool ValidateColumns(object o)
        {
            return (int)o >= 0;
        }

        /// <summary>
        /// Specifies the number of rows in the grid
        /// A value of 0 indicates that the row count should be dynamically 
        /// computed based on the number of columns (if specified) and the 
        /// number of non-collapsed children in the grid
        /// </summary>
        public int Rows
        {
            get { return (int)GetValue(RowsProperty); }
            set { SetValue(RowsProperty, value); }
        }

        /// <summary>
        /// DependencyProperty for <see cref="Rows" /> property.
        /// </summary>
        public static readonly DependencyProperty RowsProperty =
                DependencyProperty.Register(
                        "Rows",
                        typeof(int),
                        typeof(CustomPanel),
                        new FrameworkPropertyMetadata(
                                (int)0,
                                FrameworkPropertyMetadataOptions.AffectsMeasure),
                        new ValidateValueCallback(ValidateRows));

        private static bool ValidateRows(object o)
        {
            return (int)o >= 0;
        }


        #endregion Public Properties

        //-------------------------------------------------------------------
        //
        //  Protected Methods
        //
        //-------------------------------------------------------------------

        #region Protected Methods
        
        /// <summary>
        /// Overriding base behaviour, add childrens by logical Rows * Columns
        /// </summary>
        protected override UIElementCollection CreateUIElementCollection(FrameworkElement logicalParent)
        {
             
            var newCollection = base.CreateUIElementCollection(logicalParent);
            int size = Rows * Columns;

            _outputSource = new WindowOutputSource();
            _arr = new IndexedArray(Rows, '-', _outputSource, fillRequired:true);

            var conf = new Configuration()
            {
                GameSize = Rows,
                Background = CharacterContent.Field
            };

            _game = new SnakeGame(null, null, conf);

            _cursorX = 0;
            _cursorY = 0;


            for (int i = 0; i < size; i++)
            {

                //WARK: добавление новых элементов в заисимости от указанного в разметке типа (Button, Label ...)
                //Элемент могут быть кликабельные и нет
                var desiredColor = System.Drawing.Color.Aqua;
                var color = System.Windows.Media.Color.FromArgb(desiredColor.A, desiredColor.R, desiredColor.G, desiredColor.B);

                ContentControl childItem = new ContentControl();
                //childItem.Content = new Rectangle() { 
                //    Fill = new SolidColorBrush(color), 
                //    Stroke = new SolidColorBrush(Color.FromRgb(0, 0, 0))};                
                childItem.Content = new Label()
                {
                    Content = _arr[i],
                    Background = new SolidColorBrush(color),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(0, 0, 0)),
                    BorderThickness = new Thickness(1),
                    FontSize = 12,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center                    
                };
                newCollection.Add(childItem);
            }
            return newCollection;
        }
        /// <summary>
        /// Compute the desired size of this UniformGrid by measuring all of the
        /// children with a constraint equal to a cell's portion of the given
        /// constraint (e.g. for a 2 x 4 grid, the child constraint would be
        /// constraint.Width*0.5 x constraint.Height*0.25).  The maximum child
        /// width and maximum child height are tracked, and then the desired size
        /// is computed by multiplying these maximums by the row and column count
        /// (e.g. for a 2 x 4 grid, the desired size for the UniformGrid would be
        /// maxChildDesiredWidth*2 x maxChildDesiredHeight*4).
        /// </summary>
        /// <param name="constraint">Constraint</param>
        /// <returns>Desired size</returns>
        protected override Size MeasureOverride(Size constraint)
        {
            _rows = Rows;
            _columns = Columns;
            // constraint - все доступное пространство

            // Обновить цифры, если количество колонок или строк равно 0
            UpdateZeroColumnsOrRows();

            // Size - только Width и Height, X и Y нам уже не нужны
            // Здесь же уже делим доступное пространство на количество колонок и строк
            //Size childConstraint = new Size(constraint.Width / _columns, constraint.Height / _rows);

            double size = constraint.Width / _columns; 
            if(size * _rows > constraint.Height)
            {
                size = constraint.Height / _rows;
            }
            Size childConstraint = new Size(size, size);
            //Rect, Size, Point

            double maxChildDesiredWidth = 0.0;
            double maxChildDesiredHeight = 0.0;

            //  Measure each child, keeping track of maximum desired width and height.
            for (int i = 0; i < InternalChildren.Count; ++i)
            {
                UIElement child = InternalChildren[i];

                // Measure the child.
                // измеряем отведенный размер, как тот, который отведен
                // в итоге деления всего доступного пространства на количество колонок и строк
                // childContraint - все доступное пространство грубо деленное между колонками и строками
                child.Measure(childConstraint);

                // DesiredSize - размер, которым дитя желает завладеть
                // Здесь должен быть размер заданный для элемента (по-умолчанию)
                // Этим объясняется то, что DesiredSize выдает такие ничтожные значения
                // по сравнению с размером всего родителя

                // Здесь обычным методом гоняем детей по очереди,
                // чтобы получить максимально желаемый размер
                // Если обнаруживается ребенок с наибольшим запросом
                // То max устанавливается на основе его желаемого значения
                if (maxChildDesiredWidth < child.DesiredSize.Width)
                {
                    maxChildDesiredWidth = child.DesiredSize.Width;
                }

                if (maxChildDesiredHeight < child.DesiredSize.Height)
                {
                    maxChildDesiredHeight = child.DesiredSize.Height;
                }
            }           
            return new Size((maxChildDesiredWidth * _columns),(maxChildDesiredHeight * _rows));
        }

        /*
         * Потоковая компоновка для равного размера ячеек не нужна
         * childBounds должны задаваться фиксированным образом
         * (Width=Height, Width и Height одинаков для всех)
         */

        /// <summary>
        /// Arrange the children of this UniformGrid by distributing space evenly 
        /// among all of the children, making each child the size equal to a cell's
        /// portion of the given arrangeSize (e.g. for a 2 x 4 grid, the child size
        /// would be arrangeSize*0.5 x arrangeSize*0.25)
        /// </summary>
        /// <param name="arrangeSize">Arrange size - все доступное пространства родителя
        /// которое мы узакониваем между детьми</param>
        protected override Size ArrangeOverride(Size arrangeSize)
        {
            // У меня есть количество строк и количество столбцов
            // У меня есть доступная высота и ширина окна

            // Ячейки должны ужиматься 
            // Когда не достает пространства 

            // arrangedSize определяется по наименьшему доступному пространству в измерении


            double xArrangeSize = arrangeSize.Width;
            double arrangedSize = arrangeSize.Width / _columns;
            if (arrangedSize * _rows > arrangeSize.Height)
            {
                arrangedSize = arrangeSize.Height / _rows;
                xArrangeSize = arrangedSize * _columns;
            }
            // Мы сначала childBounds проинициизировали
            Rect childBounds = new Rect(0, 0, arrangedSize, arrangedSize);
            double xStep = childBounds.Width;
            double xBound = xArrangeSize - 1.0;

            // Arrange and Position each child to the same cell size
            // А затем заставили чайлдов договориться о взаимном расположении
            // передав границы-чайлдов в качестве договора
            // 
            // Общий принциц - алгоритм просто берет одну строку
            // и отправляет ее затем на новые строки
            foreach (UIElement child in InternalChildren)
            {
                // указали нашу переменную
                // в качестве договора, посредством которого
                // мы можем дальше модифицировать чайлды находящиеся в обозрении цикла 
                child.Arrange(childBounds);
                
                // пропускаем коллапснутыые чайлды (скрывшиеся не пропускаем)
                // Свойство Collapsed здесь даже не рассматривается
                // Опускаем его
                childBounds.X += xStep;
                // если X координата чайлда больше, чем границы по X
                // то закинуть чайлда на новую строку
                if (childBounds.X >= xBound)
                {
                    childBounds.Y += childBounds.Height;
                    childBounds.X = 0;
                }
            }

            return arrangeSize;
        }

        #endregion Protected Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------

        #region Private Methods

        /// <summary>
        /// If either Rows or Columns are set to 0, then dynamically compute these
        /// values based on the actual number of non-collapsed children.
        ///
        /// In the case when both Rows and Columns are set to 0, then make Rows 
        /// and Columns be equal, thus laying out in a square grid.
        /// </summary>
        private void UpdateZeroColumnsOrRows()
        {
            _columns = Columns;
            _rows = Rows;

            if ((_rows == 0) || (_columns == 0))
            {
                int nonCollapsedCount = 0;

                // First compute the actual # of non-collapsed children to be laid out
                for (int i = 0, count = InternalChildren.Count; i < count; ++i)
                {
                    UIElement child = InternalChildren[i];
                    if (child.Visibility != Visibility.Collapsed)
                    {
                        nonCollapsedCount++;
                    }
                }

                // to ensure that we have at leat one row & column, make sure
                // that nonCollapsedCount is at least 1
                if (nonCollapsedCount == 0)
                {
                    nonCollapsedCount = 1;
                }

                if (_rows == 0)
                {
                    if (_columns > 0)
                    {
                        // take FirstColumn into account, because it should really affect the result
                        _rows = (nonCollapsedCount + (_columns - 1)) / _columns;
                    }
                    else
                    {
                        // both rows and columns are unset -- lay out in a square
                        _rows = (int)Math.Sqrt(nonCollapsedCount);
                        if ((_rows * _rows) < nonCollapsedCount)
                        {
                            _rows++;
                        }
                        _columns = _rows;
                    }
                }
                else if (_columns == 0)
                {
                    // guaranteed that _rows is not 0, because we're in the else clause of the check for _rows == 0
                    _columns = (nonCollapsedCount + (_rows - 1)) / _rows;
                }
            }
        }

        #endregion Private Properties

        private int _rows;
        private int _columns;
        private char[] _value;

        private int _cursorX;
        private int _cursorY;
        
        private IndexedArray _arr; 
        private WindowOutputSource _outputSource;
        private Snake _snake;
        private SnakeGame _game;

        private bool _isGameEnded = false;

        // Тред перемещения
        // Универсальный Key

    }


}
