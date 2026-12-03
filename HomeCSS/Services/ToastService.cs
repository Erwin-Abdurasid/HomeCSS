
namespace HomeCSS.Services;

public class ToastService : IToastService, IAsyncDisposable
{
    private event EventHandler<ToastEventArgs>? OnToastify;

    public void SetOnNotifyHandler(EventHandler<ToastEventArgs> handler)
    {
        OnToastify += handler;
    }

    public void OnNotifyHandler(CommandEnum command, ToastStateEnum state)
    {
        try
        {
            OnToastify?.Invoke(null, new ToastEventArgs
            {
                Command = command,
                State = state
            });
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public void UnsetOnNotifyHandler(EventHandler<ToastEventArgs> handler)
    {
        OnToastify -= handler;
    }

    public ValueTask DisposeAsync()
    {
        OnToastify = null;

        return ValueTask.CompletedTask;
    }
}
