
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using TrainingService.Domain.IRepositories;
using TrainingService.Infrastructure.Persistence;

namespace TrainingService.Infrastructure.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly TrainingDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;
  

    private bool _rollbackOnly;
    private Exception? _failureException;
    private IDbContextTransaction? _transaction;
    private int _depth = 0;
    private string? _currentSavePoint;

    public UnitOfWork(
        TrainingDbContext context,
        ILogger<UnitOfWork> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        var isOuterTransaction = _depth == 0;

        if (isOuterTransaction)
        {
            if (_context.Database.CurrentTransaction != null)
            {
                throw new InvalidOperationException(
                    "A transaction is already in progress.");
            }

            _transaction = await _context.Database
                .BeginTransactionAsync(cancellationToken);
        }

        _depth++;

        try
        {
            await action(cancellationToken);

            if (isOuterTransaction)
            {
                await _context.SaveChangesAsync(cancellationToken);

                await _transaction!.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            if (isOuterTransaction && _transaction != null)
            {
                try
                {
                    await _transaction.RollbackAsync(
                        CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to rollback transaction.");
                }
            }

            throw;
        }
        finally
        {
            _depth--;

            if (isOuterTransaction)
            {
                if (isOuterTransaction)
                {
                    if (_transaction != null)
                    {
                        await _transaction.DisposeAsync();
                        _transaction = null;
                    }
                    _currentSavePoint = null;
                    _rollbackOnly = false;
                    _failureException = null;
                }
            }
        }
    }
    public async Task<TResult> ExecuteAsync<TResult>(
       Func<CancellationToken, Task<TResult>> action,
       CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(
            action,
            async (dbContext, operation, ct) =>
            {
                await using var transaction =
                    await dbContext.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable,
                        ct);

                try
                {
                    var result = await operation(ct);

                    await dbContext.SaveChangesAsync(ct);
                    await transaction.CommitAsync(ct);

                    return result;
                }
                catch
                {
                    try
                    {
                        await transaction.RollbackAsync(
                            CancellationToken.None);
                    }
                    catch (Exception rollbackException)
                    {
                        _logger.LogError(
                            rollbackException,
                            "Failed to rollback transaction.");
                    }

                    dbContext.ChangeTracker.Clear();

                    throw;
                }
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }
    public async Task AddSavePointAsync(
        string savePointName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savePointName);

        if (_transaction == null)
        {
            throw new InvalidOperationException(
                "No active transaction to create a savepoint.");
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _transaction.CreateSavepointAsync(
            savePointName,
            cancellationToken);

        _currentSavePoint = savePointName;
    }

    public async Task RollbackToSavePointAsync(
        string savePointName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(savePointName);

        if (_transaction == null)
        {
            throw new InvalidOperationException(
                "No active transaction to rollback to a savepoint.");
        }

        await _transaction.RollbackToSavepointAsync(
            savePointName,
            cancellationToken);
    }

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            throw new InvalidOperationException(
                "A transaction is already in progress.");
        }

        _transaction = await _context.Database
            .BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }

            _currentSavePoint = null;
        }
    }

    public async Task RollbackTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }

            _currentSavePoint = null;
        }
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
}
