
namespace HomeCSS.Models.ViewModels;

public class ManageProfileViewModel : IAsyncDisposable
{
    [Display(Name = "Contact Number")]
    public string? ContactNumberInput { get; set; }

    [Display(Name = "Date of Birth")]
    public DateTime DOBInput { get; set; }

    [Display(Name = "Email Address")]
    public string? EmailAddressInput { get; set; }

    [Display(Name = "Home Number")]
    public string? HomeNoAddressInput { get; set; }

    [Display(Name = "Street")]
    public string? StreetAddressInput { get; set; }

    [Display(Name = "Baranggay")]
    public string? BrgyAddressInput { get; set; }

    [Display(Name = "City")]
    public string? CityAddressInput { get; set; }

    [Display(Name = "Province")]
    public string? ProvAddressInput { get; set; }

    [Display(Name = "First Name")]
    public string? FirstNameInput { get; set; }

    [Display(Name = "Middle Name")]
    public string? MiddleNameInput { get; set; }

    [Display(Name = "Last Name")]
    public string? LastNameInput { get; set; }

    public bool DeleteProfile { get; set; }

    public string JoinName()
    {
        return $"{(string.IsNullOrWhiteSpace(FirstNameInput) ? "" : $"{FirstNameInput} ")}" +
            $"{(string.IsNullOrWhiteSpace(MiddleNameInput) ? "" : $"{MiddleNameInput} ")}" +
            $"{(string.IsNullOrWhiteSpace(LastNameInput) ? "" : $"{LastNameInput}")}";
    }

    public string JoinAddress()
    {
        return $"{(string.IsNullOrWhiteSpace(HomeNoAddressInput) ? "" : $"{HomeNoAddressInput}, ")}" +
            $"{(string.IsNullOrWhiteSpace(StreetAddressInput) ? "" : $"{StreetAddressInput}, ")}" +
            $"{(string.IsNullOrWhiteSpace(BrgyAddressInput) ? "" : $"{BrgyAddressInput}, ")}" +
            $"{(string.IsNullOrWhiteSpace(CityAddressInput) ? "" : $"{CityAddressInput}, ")}" +
            $"{(string.IsNullOrWhiteSpace(ProvAddressInput) ? "" : $"{ProvAddressInput}")}";
    }

    public static (string, string?, string) SplitName(string name)
    {
        string[] splitted = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (splitted.Length == 2)
        {
            return (splitted[0], null, splitted[1]);
        }
        else
        {
            return (splitted[0], splitted[1], splitted[2]);
        }
    }

    public static (string?, string?, string, string, string) SplitAddress(string address)
    {
        string[] splitted = address.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (splitted.Length == 3)
        {
            return (null, null, splitted[0].Replace(",", ""), splitted[1].Replace(",", ""), splitted[2].Replace(",", ""));
        }
        else if (splitted.Length == 4)
        {
            return (null, splitted[0].Replace(",", ""), splitted[1].Replace(",", ""), splitted[2].Replace(",", ""), splitted[3].Replace(",", ""));
        }
        else
        {
            return (splitted[0].Replace(",", ""), splitted[1].Replace(",", ""), splitted[2].Replace(",", ""), splitted[3].Replace(",", ""), splitted[4].Replace(",", ""));
        }
    }

    public void SetNameToText(string text)
    {
        FirstNameInput = text;
        MiddleNameInput = text;
        LastNameInput = text;
    }

    public void SetAddressToText(string text)
    {
        HomeNoAddressInput = text;
        StreetAddressInput = text;
        BrgyAddressInput = text;
        CityAddressInput = text;
        ProvAddressInput = text;
    }

    public ValueTask DisposeAsync()
    {
        ContactNumberInput = null;
        EmailAddressInput = null;
        HomeNoAddressInput = null;
        StreetAddressInput = null;
        BrgyAddressInput = null;
        CityAddressInput = null;
        ProvAddressInput = null;
        FirstNameInput = null;
        MiddleNameInput = null;
        LastNameInput = null;

        GC.SuppressFinalize(this);

        return ValueTask.CompletedTask;
    }
}
