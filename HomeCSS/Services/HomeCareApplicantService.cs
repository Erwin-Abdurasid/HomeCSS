namespace HomeCSS.Services;

public class HomeCareApplicantService : IHomeCareApplicantService
{
    private readonly IHomeCareApplicantRepository _homeCareAplRepo;

    public HomeCareApplicantService(IHomeCareApplicantRepository homeCareAplRepo)
    {
        _homeCareAplRepo = homeCareAplRepo;
    }

    public async Task<ApplicantDto?> GetByIdAsync(int id, CancellationToken token)
    {
        ApplicantDto? applicant;

        try
        {
            applicant = await _homeCareAplRepo.GetByIdAsync(id, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return applicant;
    }

    public async Task<List<ApplicantDto>?> GetListAsync(CancellationToken cancelToken)
    {
        List<ApplicantDto>? applicants;

        try
        {
            applicants = await _homeCareAplRepo.GetListAsync(cancelToken);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return applicants;
    }

    public async Task<bool> FindIfApplicantWithUserIdExists(string userId, CancellationToken token)
    {
        bool exists;

        try
        {
            exists = await _homeCareAplRepo.FindIfApplicantWithUserIdExists(userId, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return exists;
    }

    public async Task<ApplicantDto?> CreateAsync(Applicant dto, CancellationToken cToken)
    {
        ApplicantDto? result;

        try
        {
            result = await _homeCareAplRepo.CreateAsync(dto, cToken);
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
            result = await _homeCareAplRepo.UpdateAsync(model, cToken);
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
            result = await _homeCareAplRepo.DeleteAsync(cancellation);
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
            result = await _homeCareAplRepo.DeleteByIdAsync(id, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }
}
