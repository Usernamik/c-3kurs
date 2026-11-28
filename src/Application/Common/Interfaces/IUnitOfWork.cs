using LanguageExt;

namespace Application.Common.Interfaces;

public interface IUnitOfWork
{
    Task<Either<TError, TResult>> ExecuteInTransactionAsync<TError, TResult>(
        Func<CancellationToken, Task<Either<TError, TResult>>> action,
        CancellationToken cancellationToken);
}
