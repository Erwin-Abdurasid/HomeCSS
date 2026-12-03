namespace HomeCSS.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transaction;

    public TransactionService(ITransactionRepository transaction)
    {
        _transaction = transaction;
    }

    public async Task AddTransactionAsync(NotificationDto notification, CancellationToken token)
    {
        try
        {
            await _transaction.AddTransactionAsync(notification, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<List<NotificationListDto>?> GetListAsync(string? userId, CancellationToken token)
    {
        List<NotificationListDto>? notifListDto;

        try
        {
            notifListDto = await _transaction.GetListAsync(userId, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return notifListDto;
    }

    public async Task<Notification?> GetByIdAsync(int id, CancellationToken cToken)
    {
        Notification? notif;

        try
        {
            notif = await _transaction.GetByIdAsync(id, cToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return notif;
    }

    public async Task<bool> UpdateAsync(NotificationListDto dto, CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _transaction.UpdateAsync(dto, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<int> CountOfUnreadTransactions(string? userId, CancellationToken cancellationToken)
    {
        int result;

        try
        {
            result = await _transaction.CountOfUnreadTransactions(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }
}
