namespace HomeCSS.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _dbContext;

    public TransactionRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddTransactionAsync(NotificationDto notification, CancellationToken token)
    {
        EntityEntry state;

        try
        {
            state = await _dbContext.Notifications.AddAsync(notification.FromDto()!, token);

            if (state.State == EntityState.Added)
                await _dbContext.SaveChangesAsync(token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<List<NotificationListDto>?> GetListAsync(string? userId, CancellationToken token)
    {
        List<Notification>? notifs;

        try
        {
            notifs = await _dbContext.Notifications
                .AsNoTracking()
                .Where(x => x.ReceiverId == userId || x.SenderId == userId)
                .ToListAsync(token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return notifs.ToListDto();
    }

    public async Task<Notification?> GetByIdAsync(int id, CancellationToken cToken)
    {
        Notification? notif;

        try
        {
            notif = await _dbContext.Notifications
                .Include(x => x.BookingModel)
                .ThenInclude(y => y != null ? y.Applicant : null)
                .ThenInclude(z => z != null ? z.AppUser : null)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cToken);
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
            result = await _dbContext.Notifications.AsNoTracking()
                .Where(x => x.Id == dto.Id)
                .ExecuteUpdateAsync(props =>
                    props.SetProperty(p => p.BookingModelId, dto.BookingModelId)
                        .SetProperty(p => p.SenderId, dto.SenderId)
                        .SetProperty(p => p.ReceiverId, dto.ReceiverId)
                        .SetProperty(p => p.MessageTitle, dto.MessageTitle)
                        .SetProperty(p => p.MessageContent, dto.MessageContent)
                        .SetProperty(p => p.TimeStamp, dto.TimeStamp)
                        .SetProperty(p => p.IsRead, dto.IsRead)
                        .SetProperty(p => p.TargetUrl, dto.TargetUrl), cancellation) == 1;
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
            result = await _dbContext.Notifications
                .AsNoTracking()
                .Where(x => x.ReceiverId == userId)
                .Where(x => x.IsRead == false)
                .CountAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }
}
