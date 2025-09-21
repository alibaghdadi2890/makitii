using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Infrastructure.Data;

namespace Makitii.Infrastructure.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(ApplicationDbContext context, ILogger<TransactionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken = default)
        {
            // Use EF Core's execution strategy to support retry policies
            var strategy = _context.Database.CreateExecutionStrategy();
            
            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    _logger.LogDebug("Beginning database transaction with execution strategy");
                    
                    var result = await operation();
                    
                    await transaction.CommitAsync(cancellationToken);
                    _logger.LogDebug("Database transaction committed successfully");
                    
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Database transaction failed, rolling back");
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default)
        {
            // Use EF Core's execution strategy to support retry policies
            var strategy = _context.Database.CreateExecutionStrategy();
            
            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    _logger.LogDebug("Beginning database transaction with execution strategy");
                    
                    await operation();
                    
                    await transaction.CommitAsync(cancellationToken);
                    _logger.LogDebug("Database transaction committed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Database transaction failed, rolling back");
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }
    }
}