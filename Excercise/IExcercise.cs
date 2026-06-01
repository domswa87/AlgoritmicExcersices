namespace AlgoritmicExcersices.Excercise
{
    public interface IExcercise<TInput, TResult>
    {
        TResult Start(TInput input);
    }
}
