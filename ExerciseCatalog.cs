using AlgoritmicExcersices.Excercise;
using static AlgoritmicExcersices.Starter;

namespace AlgoritmicExcersices
{
    /// <summary>
    /// Add a new exercise here: one enum value in Starter.TestCases + one line below.
    /// Use ExerciseDefinition&lt;string, char&gt; for string input, ExerciseDefinition&lt;int[], int&gt; for arrays, etc.
    /// </summary>
    public static class ExerciseCatalog
    {
        public static IReadOnlyDictionary<TestCases, IExerciseDefinition> All { get; } =
            new Dictionary<TestCases, IExerciseDefinition>
            {
                [TestCases.FirstNonRepeteableChar] = new ExerciseDefinition<string, char>(
                    () => new FirstNonRepeteableChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [TestCases.FirstRepeatingChar] = new ExerciseDefinition<string, char>(
                    () => new FirstRepeatingChar(),
                    "abacabad", "abcdef", "abcabc"),

                [TestCases.MostFrequentChar] = new ExerciseDefinition<string, char>(
                    () => new MostFrequentChar(),
                    "abacabad", "aaaabbc", "abcabc"),

                [TestCases.LastNonRepeatingChar] = new ExerciseDefinition<string, char>(
                    () => new LastNonRepeatingChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [TestCases.SecondNonRepeatingChar] = new ExerciseDefinition<string, char>(
                    () => new SecondNonRepeatingChar(),
                    "abacabad", "aaaabbc", "abacabef"),

                [TestCases.MissingLetterInSequence] = new ExerciseDefinition<string, char>(
                    () => new MissingLetterInSequence(),
                    "abcdeg", "abcdf", "abcefg"),

                [TestCases.MaxArrayElement] = new ExerciseDefinition<int[], int>(
                    () => new MaxArrayElement(),
                    [1, 5, 3, 9, 2],
                    [-1, -5, -2],
                    [42]),
            };
    }
}
