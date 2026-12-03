namespace HomeCSS.Repositories;

public class HomeCareServiceRepository : IHomeCareServiceRepository
{
    private readonly AppDbContext _context;

    public HomeCareServiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<HomeCareServiceListDto>?> GetListAsync(CancellationToken token)
    {
        List<HomeCareServiceModel>? listOfHCSM;

        try
        {
            listOfHCSM = await _context.HomeCareServices
                .AsNoTracking()
                .ToListAsync(token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return listOfHCSM.ToDto();
    }

    public async Task<HomeCareServiceDto?> GetByIdAsync(int id, CancellationToken token)
    {
        HomeCareServiceModel? hCSM = null;

        try
        {
            hCSM = await _context.HomeCareServices
                .Include(x => x.Applicants)!
                .ThenInclude(y => y.AppUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, token);
        }
        catch (ArgumentNullException) { return default; }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return hCSM.ToDto();
    }

    public async Task<HomeCareServiceListDto?> CreateAsync(HomeCareServiceListDto dto, CancellationToken cancellation)
    {
        HomeCareServiceListDto? result = default;

        try
        {
            var entry = await _context.HomeCareServices.AddAsync(dto.FromDto()!, cancellation);

            if (entry.State == EntityState.Added)
            {
                await _context.SaveChangesAsync(cancellation);

                result = entry.Entity.ToDto(true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> UpdateAsync(HomeCareServiceListDto dto, CancellationToken cancellation)
    {
        bool result;

        try
        {
            cancellation.ThrowIfCancellationRequested();

            result = await _context.HomeCareServices
                .Where(x => x.Id == dto.Id)
                .AsNoTracking()
                .ExecuteUpdateAsync(setter => setter.SetProperty(p => p.Name, dto.Name)
                                    .SetProperty(p => p.Image, dto.Image)
                                    .SetProperty(p => p.Description, dto.Description), cancellation) == 1;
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
            EntityEntry<HomeCareServiceModel>? entry = default;

            while (index < _context.HomeCareServices.Count() && !cancellation.IsCancellationRequested)
            {
                entry = _context.HomeCareServices.Remove(_context.HomeCareServices.ToList()[index]);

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

            EntityEntry<HomeCareServiceModel>? entry = default;

            var entity = _context.HomeCareServices.FirstOrDefault(x => x.Id == id);

            if (entity != null)
            {
                entry = _context.HomeCareServices.Remove(entity);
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
