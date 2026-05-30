using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices.Excercise
{
    public interface IExcercise
    {
        char Start(string input);
    }

    public class FirstNonRepeteableChar : IExcercise
    {

        public char Start(string input)
        {
            Dictionary<char, int> dict = new();


            //Prostsza wersja

            foreach (char c in input)
            {
                if (!dict.ContainsKey(c))
                {
                    dict[c] = 1;
                }
                else
                {
                    dict[c]++;
                }
            }

            char result = '_';

            foreach (var c in input)
            {
                if (dict[c] == 1)
                {
                    result = c;
                    return result;
                }
            }
            return result;
        }
    }
}
