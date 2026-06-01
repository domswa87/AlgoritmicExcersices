using AlgoritmicExcersices.Excercise;

namespace AlgoritmicExcersices
{
    public class LoggerDecorator<TInput, TResult> : IExcercise<TInput, TResult>
    {
        private readonly IExcercise<TInput, TResult> _inner;
        private readonly string _excerciseName;
        private readonly Func<TInput, string> _formatInput;

        public LoggerDecorator(
            IExcercise<TInput, TResult> inner,
            string excerciseName,
            Func<TInput, string>? formatInput = null)
        {
            _inner = inner;
            _excerciseName = excerciseName;
            _formatInput = formatInput ?? DefaultFormat;
        }

        public TResult Start(TInput input)
        {
            Logger.Log($"-------------TEST CASE START----------------");
            Logger.Log($"INPUT: {_formatInput(input)}");

            TResult result = _inner.Start(input);

            Logger.Log($"RESULT: {result}");
            Logger.Log($"-------------TEST CASE END-------------------");

            return result;
        }

        public static void Run(
            IExcercise<TInput, TResult> exercise,
            string excerciseName,
            IEnumerable<TInput> testCases,
            Func<TInput, string>? formatInput = null)
        {
            Logger.Log($"-------------EXCERCISE START: {excerciseName} --------------");

            var decorated = new LoggerDecorator<TInput, TResult>(exercise, excerciseName, formatInput);

            foreach (TInput test in testCases)
            {
                decorated.Start(test);
            }

            Logger.Log($"-------------EXCERCISE END: {excerciseName} --------------");
        }

        private static string DefaultFormat(TInput input) => input switch
        {
            null => "null",
            Array array => FormatArray(array),
            _ => input.ToString() ?? string.Empty
        };

        private static string FormatArray(Array array)
        {
            var items = new string[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                items[i] = array.GetValue(i)?.ToString() ?? "null";
            }

            return $"[{string.Join(", ", items)}]";
        }
    }
}
