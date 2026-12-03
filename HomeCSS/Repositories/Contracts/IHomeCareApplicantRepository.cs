namespace HomeCSS.Repositories.Contracts;

public interface IHomeCareApplicantRepository
{
    Task<ApplicantDto?> GetByIdAsync(int id, CancellationToken token);
    Task<List<ApplicantDto>?> GetListAsync(CancellationToken cancelToken);
    Task<bool> FindIfApplicantWithUserIdExists(string userId, CancellationToken token);
    Task<ApplicantDto?> CreateAsync(Applicant dto, CancellationToken cToken);
    Task<bool> UpdateAsync(Applicant model, CancellationToken cToken);
    Task<bool> DeleteAsync(CancellationToken cancellation);
    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellation);
}
