namespace HomeCSS.Repositories.Contracts;

public interface IHomeCareServiceRepository
{
    Task<HomeCareServiceListDto?> CreateAsync(HomeCareServiceListDto dto, CancellationToken cancellation);
    Task<List<HomeCareServiceListDto>?> GetListAsync(CancellationToken token);
    Task<HomeCareServiceDto?> GetByIdAsync(int id, CancellationToken token);
    Task<bool> UpdateAsync(HomeCareServiceListDto dto, CancellationToken cancellation);
    Task<bool> DeleteAsync(CancellationToken cancellation);
    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellation);
}
