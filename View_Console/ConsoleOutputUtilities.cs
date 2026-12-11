using System;
using System.Collections.Generic;
using System.Text;

namespace View_Console
{
    public static class ConsoleOutputUtilities
    {
        /// <summary>
        /// Print lines in console <br/>
        /// Output: "| | line"
        /// </summary>
        /// <param name="lines">lines</param>
        public static void PrintLines(string lines)
        {
            if (lines.IsWhiteSpace())
            {
                Console.WriteLine("| | EMPTY");
            }
            else
            {
                foreach (var line in lines.Split('\n'))
                {
                    Console.WriteLine($"| | {line}");
                }
            }
        }

        /// <summary>
        /// Print lines in console <br/>
        /// Output: "| | line"
        /// </summary>
        /// <param name="lines">lines</param>
        public static void PrintLines(string[] list)
        {
            if (list.Length == 0)
            {
                Console.WriteLine("| | EMPTY");
            }
            else
            {
                foreach (var line in list)
                {
                    Console.WriteLine($"| | {line}");
                }
            }
        }
    }
}
