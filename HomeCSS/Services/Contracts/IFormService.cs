namespace HomeCSS.Services.Contracts;

public interface IFormService
{
    void SetOnFormOpenHandler(EventHandler handler);
    void UnsetOnFormOpenHandler(EventHandler handler);
    void OnFormOpenHandler();
}
