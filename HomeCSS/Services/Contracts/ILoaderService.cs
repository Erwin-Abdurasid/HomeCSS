namespace HomeCSS.Services.Contracts;

public interface ILoaderService
{
    void SetOnLoadHandler(EventHandler handler);
    void UnsetOnLoadHandler(EventHandler handler);
    void OnLoadHandler();
    void SetOnUnloadHandler(EventHandler handler);
    void UnsetOnUnloadHandler(EventHandler handler);
    void OnUnloadHandler();
}
