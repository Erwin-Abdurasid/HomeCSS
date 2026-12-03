namespace HomeCSS.Services.Contracts;

public interface IToastService
{
    void SetOnNotifyHandler(EventHandler<ToastEventArgs> handler);
    void UnsetOnNotifyHandler(EventHandler<ToastEventArgs> handler);
    void OnNotifyHandler(CommandEnum command, ToastStateEnum state);
}
