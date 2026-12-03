namespace HomeCSS.Models.ViewModels;

public class SigninViewModel
{
    [Required]
    public string? Username { get; set; }

    [Required]
    [Compare(nameof(ConfirmPassword))]
    public string? Password { get; set; }

    [Required]
    [Display(Name = "Confirm Password")]
    [Compare(nameof(Password))]
    public string? ConfirmPassword { get; set; }
}
