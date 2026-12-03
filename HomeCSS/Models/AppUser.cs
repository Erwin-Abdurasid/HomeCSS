namespace HomeCSS.Models;

public class AppUser : IdentityUser
{
    public string? Name { get; set; }

    public string? Image { get; set; }

    public DateTime DOB { get; set; }

    public string? Address { get; set; }

    // Navigations
    public Applicant? Applicant { get; set; }
}
