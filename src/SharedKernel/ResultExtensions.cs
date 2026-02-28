namespace SharedKernel;

public static class ResultExtensions
{
    extension(Result result)
    {
        public TOut Match<TOut>(Func<TOut> onSuccess, Func<Error, TOut> onFailure)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);
            ArgumentNullException.ThrowIfNull(onFailure);

            return result.IsSuccess
                ? onSuccess()
                : onFailure(result.Error);
        }

        public Result Tap(Action onSuccess)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);

            if (result.IsSuccess)
            {
                onSuccess();
            }

            return result;
        }
    }

    extension<TValue>(Result<TValue> result)
    {
        public TOut Match<TOut>(Func<TValue, TOut> onSuccess, Func<Error, TOut> onFailure)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);
            ArgumentNullException.ThrowIfNull(onFailure);

            return result.IsSuccess
                ? onSuccess(result.Value)
                : onFailure(result.Error);
        }

        public Result<TOut> Map<TOut>(Func<TValue, TOut> map)
        {
            ArgumentNullException.ThrowIfNull(map);

            return result.IsSuccess
                ? Result.Success(map(result.Value))
                : Result.Failure<TOut>(result.Error);
        }

        public Result<TOut> Bind<TOut>(Func<TValue, Result<TOut>> bind)
        {
            ArgumentNullException.ThrowIfNull(bind);

            return result.IsSuccess
                ? bind(result.Value)
                : Result.Failure<TOut>(result.Error);
        }

        public TValue? ValueOrDefault(TValue? fallback = default) =>
            result.IsSuccess ? result.Value : fallback;
    }
}
