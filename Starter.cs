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
            SecondNonRepeatingChar,
            MissingLetterInSequence,
            MaxArrayElement
        }

        public static void Start(TestCases testCase)
        {
            if (!ExerciseCatalog.All.TryGetValue(testCase, out IExerciseDefinition? definition))
            {
                return;
            }

            definition.Run(testCase.ToString());
        }
    }
}
