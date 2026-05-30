using AlgoritmicExcersices.Excercise;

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
                [Starter.TestCases.FirstNonRepeteableChar] = new ExerciseDefinition(
                    () => new FirstNonRepeteableChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [Starter.TestCases.FirstRepeatingChar] = new ExerciseDefinition(
                    () => new FirstRepeatingChar(),
                    "abacabad", "abcdef", "abcabc"),

                [Starter.TestCases.MostFrequentChar] = new ExerciseDefinition(
                    () => new MostFrequentChar(),
                    "abacabad", "aaaabbc", "abcabc"),

                [Starter.TestCases.LastNonRepeatingChar] = new ExerciseDefinition(
                    () => new LastNonRepeatingChar(),
                    "abacabad", "aaaabbc", "aaaabccc"),

                [Starter.TestCases.SecondNonRepeatingChar] = new ExerciseDefinition(
                    () => new SecondNonRepeatingChar(),
                    "abacabad", "aaaabbc", "abacabef"),
            };
    }
}
