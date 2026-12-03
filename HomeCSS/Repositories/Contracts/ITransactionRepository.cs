namespace HomeCSS.Repositories.Contracts;

public interface ITransactionRepository
{
    Task<List<NotificationListDto>?> GetListAsync(string? userId, CancellationToken token);
    Task AddTransactionAsync(NotificationDto notification, CancellationToken token);
    Task<Notification?> GetByIdAsync(int id, CancellationToken cToken);
    Task<bool> UpdateAsync(NotificationListDto dto, CancellationToken cancellation);
    Task<int> CountOfUnreadTransactions(string? userId, CancellationToken cancellationToken);
}
