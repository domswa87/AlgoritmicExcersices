using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices.Excercise
{
    public class FirstRepeatingChar : IExcercise<string, char>
    {
        public char Start(string input)
        {
            HashSet<char> seen = new();

            foreach (char c in input)
            {
                if (seen.Contains(c))
                {
                    return c;
                }

                seen.Add(c);
            }

            return '_';
        }
    }
}
