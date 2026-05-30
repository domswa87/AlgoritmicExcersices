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
            Logger.Log($"-------------EXCERCISE START: {excerciseName} --------------");
        }

        public char Start(string input)
        {
            Logger.Log($"-------------TEST CASE START: {excerciseName} --------------");
            Logger.Log($"INPUT: {input}");

            var result = _inner.Start(input);

            Logger.Log($"RESULT: {result}");
            Logger.Log($"------------TEST CASE END: {excerciseName} --------------");

            return result;
        }
    }
}
