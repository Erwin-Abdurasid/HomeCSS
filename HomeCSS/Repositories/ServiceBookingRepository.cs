namespace HomeCSS.Repositories;

public class ServiceBookingRepository : IServiceBookingRepository
{
    private readonly AppDbContext _context;

    public ServiceBookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BookingModel?> AddBookAndUpdateApplicantAvailabilityAsync(BookingDto bookInfo, ApplicantDto applicant, CancellationToken cancelToken)
    {
        bookInfo.ApplicantId = applicant.Id;
        applicant.IsNotAvailable = true;

        EntityEntry<BookingModel>? bookState;
        EntityEntry<Applicant>? aplState;

        try
        {
            bookState = await _context.Bookings.AddAsync(bookInfo.FromDto()!, cancelToken);

            if (bookState.State == EntityState.Added)
            {
                aplState = _context.Applicants.Update(applicant.FromDto()!);

                if (aplState.State == EntityState.Modified)
                    await _context.SaveChangesAsync(cancelToken);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return bookState.Entity;
    }

    public async Task<bool> UpdateBookAndApplicantAvailabilityAsync(BookingDto dto, bool isApplicant_NotAvailable, CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _context.Bookings.AsNoTracking()
                .Where(x => x.Id == dto.Id)
                .ExecuteUpdateAsync(props => props.SetProperty(x => x.ApplicantId, dto.ApplicantId)
                    .SetProperty(x => x.WorkingDate, dto.WorkingDate)
                    .SetProperty(x => x.BookAt, dto.BookAt)
                    .SetProperty(x => x.Status, dto.Status)
                    .SetProperty(x => x.Location, dto.Location)
                    .SetProperty(x => x.Is1Time, dto.Is1Time), cancellation) == 1;

            if (result == true)
            {
                result = await _context.Applicants.AsNoTracking()
                    .Where(x => x.Id == dto.ApplicantId)
                    .ExecuteUpdateAsync(props => props
                        .SetProperty(x => x.IsNotAvailable, isApplicant_NotAvailable), cancellation) == 1;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<List<BookingDto>?> GetListAsync(CancellationToken cancellation)
    {
        List<BookingDto>? bookings;

        try
        {
            var data = await _context.Bookings
                .Include(x => x.Applicant)
                .ThenInclude(y => y != null ? y.AppUser : null)
                .AsNoTracking().ToListAsync(cancellation);

            bookings = data.ToDto();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return bookings;
    }

    public async Task<BookingDto?> CreateAsync(BookingDto dto, CancellationToken cancellation)
    {
        BookingDto? result = default;

        try
        {
            var entry = await _context.Bookings.AddAsync(dto.FromDto()!, cancellation);

            if (entry.State == EntityState.Added)
            {
                await _context.SaveChangesAsync(cancellation);

                result = entry?.Entity.ToDto()!;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> UpdateAsync(BookingDto dto, CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _context.Bookings.AsNoTracking()
                .Where(x => x.Id == dto.Id)
                .ExecuteUpdateAsync(props => props
                    .SetProperty(x => x.ApplicantId, dto.ApplicantId)
                    .SetProperty(x => x.WorkingDate, dto.WorkingDate)
                    .SetProperty(x => x.BookAt, dto.BookAt)
                    .SetProperty(x => x.Status, dto.Status)
                    .SetProperty(x => x.Location, dto.Location)
                    .SetProperty(x => x.Is1Time, dto.Is1Time), cancellation) == 1;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> DeleteAsync(CancellationToken cancellation)
    {
        bool result = default;

        try
        {
            cancellation.ThrowIfCancellationRequested();

            int index = 0;
            EntityEntry<BookingModel>? entry = default;

            while (index < _context.Bookings.Count() && !cancellation.IsCancellationRequested)
            {
                entry = _context.Bookings.Remove(_context.Bookings.ToList()[index]);

                index++;
            }

            if (entry?.State == EntityState.Deleted)
            {
                result = true;

                await _context.SaveChangesAsync(cancellation);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> DeleteByIdAsync(int id, CancellationToken cancellation)
    {
        bool result = default;

        try
        {
            cancellation.ThrowIfCancellationRequested();

            EntityEntry<BookingModel>? entry = default;

            var entity = _context.Bookings.FirstOrDefault(x => x.Id == id);

            if (entity != null)
            {
                entry = _context.Bookings.Remove(entity);
            }

            if (entry?.State == EntityState.Deleted)
            {
                result = true;

                await _context.SaveChangesAsync(cancellation);
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }
}
