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
            MostFrequentChar,
            LastNonRepeatingChar,
            SecondNonRepeatingChar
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
                case TestCases.MostFrequentChar:
                    Start_MostFrequentChar(TestCases.MostFrequentChar.ToString());
                    break;
                case TestCases.LastNonRepeatingChar:
                    Start_LastNonRepeatingChar(TestCases.LastNonRepeatingChar.ToString());
                    break;
                case TestCases.SecondNonRepeatingChar:
                    Start_SecondNonRepeatingChar(TestCases.SecondNonRepeatingChar.ToString());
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

        private static void Start_MostFrequentChar(string excerciseName)
        {
            IExcercise mostFrequent = new MostFrequentChar();
            IExcercise loggerDecorator = new LoggerDecorator(mostFrequent, excerciseName);

            List<string> TestCases = new List<string>
            {
                "abacabad",
                "aaaabbc",
                "abcabc"
            };

            foreach (string test in TestCases)
            {
                loggerDecorator.Start(test);
            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }

        private static void Start_LastNonRepeatingChar(string excerciseName)
        {
            IExcercise lastNonRepeating = new LastNonRepeatingChar();
            IExcercise loggerDecorator = new LoggerDecorator(lastNonRepeating, excerciseName);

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

        private static void Start_SecondNonRepeatingChar(string excerciseName)
        {
            IExcercise secondNonRepeating = new SecondNonRepeatingChar();
            IExcercise loggerDecorator = new LoggerDecorator(secondNonRepeating, excerciseName);

            List<string> TestCases = new List<string>
            {
                "abacabad",
                "aaaabbc",
                "abacabef"
            };

            foreach (string test in TestCases)
            {
                loggerDecorator.Start(test);
            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }
    }
}
