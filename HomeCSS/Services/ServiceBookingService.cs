

namespace HomeCSS.Services;

public class ServiceBookingService : IServiceBookingService
{
    private readonly IServiceBookingRepository _srvcBookRepo;

    public ServiceBookingService(IServiceBookingRepository srvcBookRepo)
    {
        _srvcBookRepo = srvcBookRepo;
    }

    public async Task<BookingModel?> AddBookAndUpdateApplicantAvailabilityAsync(BookingDto bookInfo, ApplicantDto applicant, CancellationToken token)
    {
        BookingModel? result;

        try
        {
            result = await _srvcBookRepo.AddBookAndUpdateApplicantAvailabilityAsync(bookInfo, applicant, token);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<bool> UpdateBookAndApplicantAvailabilityAsync(BookingDto dto, bool isApplicant_NotAvailable, CancellationToken cancellation)
    {
        bool result;

        try
        {
            result = await _srvcBookRepo.UpdateBookAndApplicantAvailabilityAsync(dto, isApplicant_NotAvailable, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<List<BookingDto>?> GetListAsync(CancellationToken cancellation)
    {
        List<BookingDto>? result;

        try
        {
            result = await _srvcBookRepo.GetListAsync(cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }

    public async Task<BookingDto?> CreateAsync(BookingDto dto, CancellationToken cancellation)
    {
        BookingDto? result;

        try
        {
            result = await _srvcBookRepo.CreateAsync(dto, cancellation);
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
            result = await _srvcBookRepo.UpdateAsync(dto, cancellation);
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
            result = await _srvcBookRepo.DeleteAsync(cancellation);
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
            result = await _srvcBookRepo.DeleteByIdAsync(id, cancellation);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return result;
    }
}
