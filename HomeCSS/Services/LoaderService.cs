namespace HomeCSS.Services;

public class LoaderService : ILoaderService, IAsyncDisposable
{
    private event EventHandler? OnLoadEvent;
    private event EventHandler? OnUnloadEvent;

    public void OnLoadHandler()
    {
        try
        {
            OnLoadEvent?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public void OnUnloadHandler()
    {
        try
        {
            OnUnloadEvent?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public void SetOnLoadHandler(EventHandler handler)
    {
        OnLoadEvent += handler;
    }

    public void UnsetOnLoadHandler(EventHandler handler)
    {
        OnLoadEvent -= handler;
    }

    public void SetOnUnloadHandler(EventHandler handler)
    {
        OnUnloadEvent += handler;
    }

    public void UnsetOnUnloadHandler(EventHandler handler)
    {
        OnUnloadEvent -= handler;
    }

    public ValueTask DisposeAsync()
    {
        OnLoadEvent = null;
        OnUnloadEvent = null;

        GC.SuppressFinalize(this);

        return ValueTask.CompletedTask;
    }
}
