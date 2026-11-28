using Application.Common.Interfaces;
using LanguageExt;

namespace Infrastructure.Persistence;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public async Task<Either<TError, TResult>> ExecuteInTransactionAsync<TError, TResult>(
        Func<CancellationToken, Task<Either<TError, TResult>>> action,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await action(cancellationToken);

            if (result.IsLeft)
            {
                await transaction.RollbackAsync(cancellationToken);

                return result;
            }

            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
