namespace HomeCSS.Models;

public class Applicant
{
    public int Id { get; set; }

    [ForeignKey(nameof(HomeCareServiceModel))]
    public int HomeCareServiceModelId { get; set; }

    [ForeignKey(nameof(AppUser))]
    public string? AppUserId { get; set; }

    public bool IsPerson { get; set; }

    public decimal Price { get; set; }

    public bool IsNotAvailable { get; set; }

    // Navigations
    public HomeCareServiceModel? HomeCareServiceModel { get; set; }
    public AppUser? AppUser { get; set; }
    public ICollection<BookingModel>? BookingModels { get; set; }
}
