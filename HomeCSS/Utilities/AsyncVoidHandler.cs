namespace HomeCSS.Utilities;

public static class AsyncVoidHandler
{
    public static async void CustomAwait(this Task method, Action? successHandler = null, Action<string>? errorHandler = null)
    {
        try
        {
            await method;

            successHandler?.Invoke();
        }
        catch (Exception ex)
        {
            errorHandler?.Invoke(ex.Message);
        }
    }
}
