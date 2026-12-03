namespace HomeCSS.EventArgsFiles;

public class ToastEventArgs : EventArgs
{
    public CommandEnum Command { get; set; }
    public ToastStateEnum State { get; set; }
}
