namespace HomeCSS.Models.ViewModels;

public class AdminViewModel
{
    [SupplyParameterFromForm(FormName = "hcs-c-form")]
    public HomeCareServiceListDto HCS_Create { get; set; } = new();

    public List<HomeCareServiceListDto>? HCS_Read { get; set; }

    [SupplyParameterFromForm(FormName = "hcs-u-form")]
    public HomeCareServiceListDto HCS_Update { get; set; } = new();

    [SupplyParameterFromForm(FormName = "hcs-d-form")]
    public DeleteModel HCS_Delete { get; set; } = new();

    [SupplyParameterFromForm(FormName = "apl-c-form")]
    public Applicant Apl_Create { get; set; } = new();

    public List<ApplicantDto>? Apl_Read { get; set; }

    [SupplyParameterFromForm(FormName = "apl-u-form")]
    public Applicant Apl_Update { get; set; } = new();

    [SupplyParameterFromForm(FormName = "apl-d-form")]
    public DeleteModel Apl_Delete { get; set; } = new();

    [SupplyParameterFromForm(FormName = "books-c-form")]
    public BookingDto Books_Create { get; set; } = new();

    public List<BookingDto>? Books_Read { get; set; }

    [SupplyParameterFromForm(FormName = "books-u-form")]
    public BookingDto Books_Update { get; set; } = new();

    [SupplyParameterFromForm(FormName = "books-d-form")]
    public DeleteModel Books_Delete { get; set; } = new();
}
