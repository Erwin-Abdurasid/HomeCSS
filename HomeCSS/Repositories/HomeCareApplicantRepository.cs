namespace HomeCSS.Repositories;

public class HomeCareApplicantRepository : IHomeCareApplicantRepository
{
    private readonly AppDbContext _context;

    public HomeCareApplicantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicantDto?> GetByIdAsync(int id, CancellationToken cancelToken)
    {
        Applicant? applicant;

        try
        {
            applicant = await _context.Applicants
                .Include(x => x.HomeCareServiceModel)
                .Include(x => x.AppUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancelToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return applicant.ToDto();
    }

    public async Task<List<ApplicantDto>?> GetListAsync(CancellationToken cancelToken)
    {
        List<Applicant>? applicants;

        try
        {
            applicants = await _context.Applicants
                .Include(x => x.HomeCareServiceModel)
                .Include(x => x.AppUser)
                .AsNoTracking()
                .ToListAsync(cancelToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return applicants.ToDto();
    }

    public async Task<bool> FindIfApplicantWithUserIdExists(string userId, CancellationToken cancelToken)
    {
        bool exists;

        try
        {
            exists = await _context.Applicants
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.AppUserId == userId, cancelToken) != null;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return exists;
    }

    public async Task<ApplicantDto?> CreateAsync(Applicant model, CancellationToken cToken)
    {
        ApplicantDto? result = default;

        try
        {
            var entry = await _context.Applicants.AddAsync(model, cToken);

            if (entry.State == EntityState.Added)
            {
                await _context.SaveChangesAsync(cToken);

                result = entry.Entity.ToDto()!;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> UpdateAsync(Applicant model, CancellationToken cToken)
    {
        bool result;

        try
        {
            result = await _context.Applicants.AsNoTracking()
                .Where(x => x.Id == model.Id)
                .ExecuteUpdateAsync(props => props
                    .SetProperty(x => x.AppUserId, model.AppUserId)
                    .SetProperty(x => x.HomeCareServiceModelId, model.HomeCareServiceModelId)
                    .SetProperty(x => x.IsPerson, model.IsPerson)
                    .SetProperty(x => x.IsNotAvailable, model.IsNotAvailable)
                    .SetProperty(x => x.Price, model.Price), cToken) == 1;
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
            EntityEntry<Applicant>? entry = default;

            while (index < _context.Applicants.Count() && !cancellation.IsCancellationRequested)
            {
                entry = _context.Applicants.Remove(_context.Applicants.ToList()[index]);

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

            EntityEntry<Applicant>? entry = default;

            var entity = _context.Applicants.FirstOrDefault(x => x.Id == id);

            if (entity != null)
            {
                entry = _context.Applicants.Remove(entity);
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
