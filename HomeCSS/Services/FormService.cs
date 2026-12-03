
namespace HomeCSS.Services;

public class FormService : IFormService, IAsyncDisposable
{
    private event EventHandler? OnFormOpen;

    public void SetOnFormOpenHandler(EventHandler handler)
    {
        OnFormOpen += handler;
    }

    public void UnsetOnFormOpenHandler(EventHandler handler)
    {
        OnFormOpen -= handler;
    }

    public void OnFormOpenHandler()
    {
        try
        {
            OnFormOpen?.Invoke(null, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public ValueTask DisposeAsync()
    {
        OnFormOpen = null;

        return ValueTask.CompletedTask;
    }
}
