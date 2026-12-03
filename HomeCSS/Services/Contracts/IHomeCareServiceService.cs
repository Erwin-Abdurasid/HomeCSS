namespace HomeCSS.Services.Contracts;

public interface IHomeCareServiceService
{
    Task<HomeCareServiceListDto?> CreateAsync(HomeCareServiceListDto dto, CancellationToken cancellation);
    Task<List<HomeCareServiceListDto>?> GetListAsync(CancellationToken token);
    Task<HomeCareServiceDto?> GetByIdAsync(int id, CancellationToken token);
    Task<bool> UpdateAsync(HomeCareServiceListDto dto, CancellationToken cancellation);
    Task<bool> DeleteAsync(CancellationToken cancellation);
    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellation);
}
