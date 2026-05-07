using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalValueOfVariable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] operations = { "--X", "X++", "X++" };

            int x = 0;

            for (int i = 0; i < operations.Length; i++)
            {
                switch (operations[i])
                {
                    case "X++":
                        x++;
                        break;
                    case "++X":
                        ++x;
                        break;
                    case "X--":
                        x--;
                        break;
                    case "--X":
                        --x;
                        break;
                }
            }
            Console.WriteLine(x);
        }
    }
}
