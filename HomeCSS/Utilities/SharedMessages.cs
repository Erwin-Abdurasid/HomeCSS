namespace HomeCSS.Utilities;

public static class SharedMessages
{
    // Errors
    public const string CommonError = "Something wrong has occurred!";

    // Notifications Messages
    public static string? GetMessageContent(string key, bool isReceiver, string name)
    {
        return key switch
        {
            "Key=TransactionMessage" => isReceiver ? $"Congratulations! You have been hired by {name}." : $"You hired {name}.",
            _ => null
        };
    }
}
