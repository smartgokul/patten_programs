using System.Globalization;

namespace CreationalPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string patternOutput = string.Empty;
            try
            {
                while (true)
                {
                    Console.WriteLine("Enter Pattern Type (1/2/3/4/5/6/7/8/9/10) or 'exit' to quit:");
                    var input = Console.ReadLine();
                    if (input?.ToLower() == "exit")
                        break;

                    Console.WriteLine("Enter the Row :");
                    int row = int.Parse(Console.ReadLine() ?? "5");
                    Console.WriteLine("Enter the Column :");
                    int colum = int.Parse(Console.ReadLine() ?? "5");
                    if (input == "1")
                    {
                        patternOutput = new Pattern1(row, colum).GetPattern();
                    }
                    else if (input == "2")
                    {
                        patternOutput = new Pattern2(row, colum).GetPattern();
                    }
                    else if (input == "3")
                    {
                        patternOutput = new Pattern3(row, colum).GetPattern();
                    }
                    else if (input == "4")
                    {
                        patternOutput = new Pattern4(row, colum).GetPattern();
                    }
                    else if (input == "5")
                    {
                        patternOutput = new Pattern5(row, colum).GetPattern();
                    }
                    else if (input == "6")
                    {
                        patternOutput = new Pattern6(row, colum).GetPattern();
                    }
                    else if (input == "7")
                    {
                        patternOutput = new Pattern7(row, colum).GetPattern();
                    }
                    else if (input == "8")
                    {
                        patternOutput = new Pattern8(row, colum).GetPattern();
                    }
                    else if (input == "9")
                    {
                        patternOutput = new Pattern9(row, colum).GetPattern();
                    }
                    else if (input == "10")
                    {
                        patternOutput = new Pattern10(row, colum).GetPattern();
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter 1, 2,3,4,5,6,7,8,9,10 or 'exit'.");
                    }
                    Console.WriteLine("==========Output============\n");
                    Console.WriteLine(patternOutput);
                    Console.WriteLine("============================\n");
                }
            }
            catch (Exception)
            {
                //ignoring the errors
            }
        }
    }

    public interface IPattern
    {

        int Row { get; }

        int Colum { get; }

        string GetPattern();
    }

    public class Pattern1 : IPattern
    {
        private int _row;
        private int _colum;
        public Pattern1(int row, int colum = 0)
        {
            _row = row;
            _colum = colum;
        }

        public int Row { get => _row; }
        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;
            var space = _row - 1;
            for (int i = 1; i <= _row; i++)
            {
                for (space = 1; space <= (_row - i); space++)
                {
                    pattern += $" ";
                }

                for (var j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                for (var k = i - 1; k >= 1; k--)
                {
                    pattern += $"{k}";
                }
                pattern += "\n";
            }

            return pattern;
        }
    }

    public class Pattern2 : IPattern
    {
        private int _row;
        private int _colum;
        public Pattern2(int row, int colum = 0)
        {
            _row = row;
            _colum = colum;
        }

        public int Row { get => _row; }
        public int Colum { get => _colum; }
        public string GetPattern()
        {
            string pattern = string.Empty;
            for (int i = 1; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{i}";
                }
                pattern += "\n";
            }
            return pattern;
        }
    }

    public class Pattern3 : IPattern
    {
        private int _row;
        private int _colum;
        public Pattern3(int row, int colum = 0)
        {
            _row = row;
            _colum = colum;
        }
        public int Row { get => _row; }
        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;
            // implementation of pattern 3 for the increasing numbers in each row
            for (int i = 1; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }

            // implementation of pattern 3 for the decreasing numbers in each row
            for (int i = _row - 1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }
            return pattern;
        }
    }

    public class Pattern4 : IPattern
    {
        private int _row;

        private int _colum;
        public Pattern4(int row, int colum = 0)
        {
            _row = row;
            _colum = colum;
        }
        public int Row { get => _row; }
        public int Colum { get => _colum; }
        public string GetPattern()
        {
            string pattern = string.Empty;
            // implementation of pattern 4 for the decreing the numbers in each row

            for (int i = _row; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }

            // implementation of pattern 4 for the increasing numbers in each row

            for (int i = 2; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }

            return pattern;
        }
    }

    public class Pattern5 : IPattern
    {
        private int _row;
        private int _colum;
        public Pattern5(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }
        public int Row { get => _row; }

        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;
            // case when print 0 and 1 in the pattern
            for (int i = 1; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    if ((i + j) % 2 == 0)
                    {
                        pattern += "1";
                    }
                    else
                    {
                        pattern += "0";
                    }
                }
                pattern += "\n";
            }
            return pattern;
        }
    }

    public class Pattern6 : IPattern
    {
        private int _row;
        private int _colum;

        public Pattern6(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }

        public int Row { get => _row; }
        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;
            //case when prin the number as given format
            var incrementNumber = 1;
            for (int i = 1; i < _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{incrementNumber++}";
                }
                pattern += $"\n";
            }
            return pattern;
        }
    }

    public class Pattern7 : IPattern
    {
        private int _row;
        private int _colum;

        public Pattern7(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }

        public int Row { get => _row; }

        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;

            //case where incressing the number with new line 
            for (int i = 1; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }

            //cas where decressing the number with new line
            for (int i = (_row - 1); i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                pattern += "\n";
            }
            return pattern;
        }
    }

    public class Pattern8 : IPattern
    {
        private int _row;
        private int _colum;

        public Pattern8(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }
        public int Row { get => _row; }
        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;
            // case where print the number with given pattern
            //   1
            //  121
            //  1331
            //  14641

            for (int i = 0; i <= _row; i++)
            {
                int increment = 1;
                for (int j = i; j <= _row - 1; j++)
                {
                    pattern += $" ";
                }

                for (int k = 0; k <= i; k++)
                {
                    pattern += $"{increment} ";
                    increment = increment * (i - k) / (k + 1);
                }
                
                pattern += "\n";
            }
            return pattern;
        }
    }

    public class Pattern9 : IPattern
    {
        private int _row;
        private int _colum;

        public Pattern9(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }
        public int Row { get => _row; }
        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;

            // where pattern to print the number from start to complate one by one

            for (int i = _row; i > 0; i--)
            {
                for (int j = _row; j >= i; j--)
                {
                    pattern += $"{j}";
                }           
                pattern += "\n";
            }

            return pattern;
        }
    }

    public class Pattern10 : IPattern
    {
        private int _row;
        private int _colum;

        public Pattern10(int row, int colum)
        {
            _row = row;
            _colum = colum;
        }

        public int Row { get => _row; }

        public int Colum { get => _colum; }

        public string GetPattern()
        {
            string pattern = string.Empty;

            // case where print the number fill empty space with (*)
            for (int i = 1; i <= _row; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    pattern += $"{j}";
                }
                for (int k = (_row - 1); k >= i; k--)
                {
                    pattern += $"*";
                }
                pattern += "\n";
            }
            return pattern;
        }
    }
}
