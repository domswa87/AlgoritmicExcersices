using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices.Excercise
{
    public class LastNonRepeatingChar : IExcercise<string, char>
    {
        public char Start(string input)
        {
            Dictionary<char, int> counts = new();

            foreach (char c in input)
            {
                if (!counts.ContainsKey(c))
                {
                    counts[c] = 1;
                }
                else
                {
                    counts[c]++;
                }
            }

            for (int i = input.Length - 1; i >= 0; i--)
            {
                char c = input[i];
                if (counts[c] == 1)
                {
                    return c;
                }
            }

            return '_';
        }
    }
}
