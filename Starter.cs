using AlgoritmicExcersices.Excercise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices
{
    public class Starter
    {
        public enum TestCases
        {
            FirstNonRepeteableChar,
            FirstRepeatingChar,
            Case3,
            Case4,
            Case5
        }

        public static void Start(TestCases testCase)
        {
            switch (testCase)
            {
                case TestCases.FirstNonRepeteableChar:
                    Start_FirstNonRepeteableChar(TestCases.FirstNonRepeteableChar.ToString());
                    break;
                case TestCases.FirstRepeatingChar:
                    Start_FirstRepeatingChar(TestCases.FirstRepeatingChar.ToString());
                    break;
                case TestCases.Case3:
                    break;
                case TestCases.Case4:
                    break;
                case TestCases.Case5:
                    break;
                default:
                    break;
            }

        }

        private static void Start_FirstNonRepeteableChar(string excerciseName)
        {
            IExcercise firstNonRepeating = new FirstNonRepeteableChar();
            IExcercise loggerDecorator = new LoggerDecorator(firstNonRepeating, excerciseName);

            List<string> TestCases = new List<string>
            {
                "abacabad",
                "aaaabbc",
                "aaaabccc"
            };

            foreach (string test in TestCases)
            {
                loggerDecorator.Start(test);

            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }

        private static void Start_FirstRepeatingChar(string excerciseName)
        {
            IExcercise firstRepeating = new FirstRepeatingChar();
            IExcercise loggerDecorator = new LoggerDecorator(firstRepeating, excerciseName);

            List<string> TestCases = new List<string>
            {
                "abacabad",
                "abcdef",
                "abcabc"
            };

            foreach (string test in TestCases)
            {
                loggerDecorator.Start(test);
            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }
    }
}
