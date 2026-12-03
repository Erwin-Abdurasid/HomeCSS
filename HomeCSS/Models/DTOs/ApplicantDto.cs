namespace HomeCSS.Models.DTOs;

public class ApplicantDto
{
    public int Id { get; set; }

    public int HomeCareServiceModelId { get; set; }

    public string? AppUserId { get; set; }

    public string? Name { get; set; }

    public string? Image { get; set; }

    public string? CategoryName { get; set; }

    public bool IsPerson { get; set; }

    public DateTime DOB { get; set; }

    public decimal Price { get; set; }

    public string? ContactNumber { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public bool IsNotAvailable { get; set; }
}
