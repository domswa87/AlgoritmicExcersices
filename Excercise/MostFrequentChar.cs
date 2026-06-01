using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices.Excercise
{
    public class MostFrequentChar : IExcercise<string, char>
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

            int maxCount = counts.Values.Max();

            foreach (char c in input)
            {
                if (counts[c] == maxCount)
                {
                    return c;
                }
            }

            return '_';
        }
    }
}
