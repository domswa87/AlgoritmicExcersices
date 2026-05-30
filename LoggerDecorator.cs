using AlgoritmicExcersices.Excercise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmicExcersices
{
    public class LoggerDecorator : IExcercise
    {
        private readonly IExcercise _inner;
        private readonly string excerciseName;

        public LoggerDecorator(IExcercise inner, string excerciseName)
        {
            _inner = inner;
            this.excerciseName = excerciseName;
        }

        public char Start(string input)
        {
            Logger.Log($"-------------TEST CASE START----------------");
            Logger.Log($"INPUT: {input}");

            var result = _inner.Start(input);

            Logger.Log($"RESULT: {result}");
            Logger.Log($"-------------TEST CASE END-------------------");

            return result;
        }

        public static void Run(IExcercise exercise, string excerciseName, IEnumerable<string> testCases)
        {
            Logger.Log($"-------------EXCERCISE START: {excerciseName} --------------");

            var decorated = new LoggerDecorator(exercise, excerciseName);

            foreach (string test in testCases)
            {
                decorated.Start(test);
            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }
    }
}
