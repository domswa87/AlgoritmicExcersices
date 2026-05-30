using AlgoritmicExcersices.Excercise;
using static AlgoritmicExcersices.Starter;

namespace AlgoritmicExcersices
{
    public record ExerciseDefinition(Func<IExcercise> Create, params string[] TestCases);

    /// <summary>
    /// Add a new exercise here: one enum value in Starter.TestCases + one line below.
    /// </summary>
    public static class ExerciseCatalog
    {
        public static IReadOnlyDictionary<Starter.TestCases, ExerciseDefinition> All { get; } =
            new Dictionary<Starter.TestCases, ExerciseDefinition>
            {
                [TestCases.FirstNonRepeteableChar] = new ExerciseDefinition(
                    () => new FirstNonRepeteableChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [TestCases.FirstRepeatingChar] = new ExerciseDefinition(
                    () => new FirstRepeatingChar(),
                    "abacabad", "abcdef", "abcabc"),

                [TestCases.MostFrequentChar] = new ExerciseDefinition(
                    () => new MostFrequentChar(),
                    "abacabad", "aaaabbc", "abcabc"),

                [TestCases.LastNonRepeatingChar] = new ExerciseDefinition(
                    () => new LastNonRepeatingChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [TestCases.SecondNonRepeatingChar] = new ExerciseDefinition(
                    () => new SecondNonRepeatingChar(),
                    "abacabad", "aaaabbc", "abacabef"),

                [TestCases.MissingLetterInSequence] = new ExerciseDefinition(
                    () => new MissingLetterInSequence(),
                    "abcdeg", "abcdf", "abcefg"),
            };
    }
}
