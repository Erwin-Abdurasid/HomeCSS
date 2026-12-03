namespace HomeCSS.Models.DTOs;

public class BookingDto
{
    public int Id { get; set; }

    public int ApplicantId { get; set; }

    public string? ApplicantName { get; set; }

    public DateTime WorkingDate { get; set; }

    public DateTime BookAt { get; set; }

    public StatusEnum Status { get; set; }

    public string? Location { get; set; }

    public bool Is1Time { get; set; }
}
