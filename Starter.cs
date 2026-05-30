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
            MissingLetterInSequence
        }

        public static void Start(TestCases testCase)
        {
            if (!ExerciseCatalog.All.TryGetValue(testCase, out ExerciseDefinition? definition))
            {
                return;
            }

            LoggerDecorator.Run(definition.Create(), testCase.ToString(), definition.TestCases);
        }
    }
}
