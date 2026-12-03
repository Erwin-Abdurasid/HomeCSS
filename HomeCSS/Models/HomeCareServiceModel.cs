namespace HomeCSS.Models;

public class HomeCareServiceModel
{
    public int Id { get; set; }

    [Required]
    public string? Name { get; set; }

    public string? Image { get; set; }

    public string? Description { get; set; }

    // Navigations
    public ICollection<Applicant>? Applicants { get; set; }
}
