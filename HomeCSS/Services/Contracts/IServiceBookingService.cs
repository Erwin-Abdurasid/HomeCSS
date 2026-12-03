namespace HomeCSS.Services.Contracts;

public interface IServiceBookingService
{
    Task<BookingModel?> AddBookAndUpdateApplicantAvailabilityAsync(BookingDto bookInfo, ApplicantDto applicant, CancellationToken token);
    Task<bool> UpdateBookAndApplicantAvailabilityAsync(BookingDto dto, bool isApplicant_NotAvailable, CancellationToken cancellation);
    Task<List<BookingDto>?> GetListAsync(CancellationToken cancellation);
    Task<BookingDto?> CreateAsync(BookingDto dto, CancellationToken cancellation);
    Task<bool> UpdateAsync(BookingDto dto, CancellationToken cancellation);
    Task<bool> DeleteAsync(CancellationToken cancellation);
    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellation);
}
