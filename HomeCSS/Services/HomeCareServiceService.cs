
namespace HomeCSS.Services;

public class HomeCareServiceService : IHomeCareServiceService
{
    private readonly IHomeCareServiceRepository _homeCareSrvcRepo;

    public HomeCareServiceService(IHomeCareServiceRepository homeCareSrvcRepo)
    {
        _homeCareSrvcRepo = homeCareSrvcRepo;
    }

    public async Task<HomeCareServiceDto?> GetByIdAsync(int id, CancellationToken token)
    {
        HomeCareServiceDto? hCSM;

        try
        {
            hCSM = await _homeCareSrvcRepo.GetByIdAsync(id, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return hCSM;
    }

    public async Task<List<HomeCareServiceListDto>?> GetListAsync(CancellationToken token)
    {
        List<HomeCareServiceListDto>? listOfHCSM;

        try
        {
            listOfHCSM = await _homeCareSrvcRepo.GetListAsync(token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return listOfHCSM;
    }

    public async Task<bool> UpdateAsync(HomeCareServiceListDto dto, CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _homeCareSrvcRepo.UpdateAsync(dto, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<HomeCareServiceListDto?> CreateAsync(HomeCareServiceListDto dto, CancellationToken cancellation)
    {
        HomeCareServiceListDto? result;

        try
        {
            result = await _homeCareSrvcRepo.CreateAsync(dto, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> DeleteAsync(CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _homeCareSrvcRepo.DeleteAsync(cancellation);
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
        bool result;

        try
        {
            result = await _homeCareSrvcRepo.DeleteByIdAsync(id, cancellation);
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
