namespace AlgoritmicExcersices.Excercise
{
    public class MaxArrayElement : IExcercise<int[], int>
    {
        public int Start(int[] input)
        {
            int max = input[0];

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] > max)
                {
                    max = input[i];
                }
            }

            return max;
        }
    }
}
