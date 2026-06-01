namespace AlgoritmicExcersices.Excercise
{
    public class MissingLetterInSequence : IExcercise<string, char>
    {
        public char Start(string input)
        {
            for (int i = 0; i < input.Length - 1; i++)
            {
                if (input[i + 1] - input[i] > 1)
                {
                    return (char)(input[i] + 1);
                }
            }

            return (char)(input[^1] + 1);
        }
    }
}
