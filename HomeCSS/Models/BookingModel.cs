namespace HomeCSS.Models;

public class BookingModel
{
    public int Id { get; set; }

    public int ApplicantId { get; set; }

    [Required]
    public DateTime WorkingDate { get; set; }

    [Required]
    public DateTime BookAt { get; set; }

    [EnumDataType(typeof(StatusEnum))]
    public StatusEnum Status { get; set; }

    [Required]
    public string? Location { get; set; }

    [Required]
    public bool Is1Time { get; set; }

    // Navigations
    public Applicant? Applicant { get; set; }
    public Notification? Notification { get; set; }
}