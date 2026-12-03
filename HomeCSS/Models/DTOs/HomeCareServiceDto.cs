namespace HomeCSS.Models.DTOs;

public class HomeCareServiceDto
{
    public string? Name { get; set; }

    public string? Image { get; set; }

    public string? Description { get; set; }

    public ICollection<ApplicantListDto>? Applicants { get; set; }
}
