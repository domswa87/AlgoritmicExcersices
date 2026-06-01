using AlgoritmicExcersices.Excercise;

namespace AlgoritmicExcersices
{
    public interface IExerciseDefinition
    {
        void Run(string exerciseName);
    }

    public record ExerciseDefinition<TInput, TResult>(
        Func<IExcercise<TInput, TResult>> Create,
        params TInput[] TestCases) : IExerciseDefinition
    {
        public void Run(string exerciseName) {
            var created = Create();
            LoggerDecorator<TInput, TResult>.Run(created, exerciseName, TestCases);
        }
    }
}
