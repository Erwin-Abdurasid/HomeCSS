namespace HomeCSS.Models.DTOs;

public class NotificationListDto
{
    public int Id { get; set; }

    public int BookingModelId { get; set; }

    public string? SenderId { get; set; }

    public string? ReceiverId { get; set; }

    public string? MessageTitle { get; set; }

    public string? MessageContent { get; set; }

    public DateTime TimeStamp { get; set; }

    public bool IsRead { get; set; }

    public string? TargetUrl { get; set; }
}
