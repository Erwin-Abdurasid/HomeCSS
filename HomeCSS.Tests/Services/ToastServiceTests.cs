using HomeCSS.EventArgsFiles;
using HomeCSS.Services;
using HomeCSS.Utilities;

namespace HomeCSS.Tests.Services;

public class ToastServiceTests
{
    private readonly ToastService _toastSrvc;
    private string _variable = "";

    public ToastServiceTests()
    {
        _toastSrvc = new ToastService();
    }

    [Fact]
    public void SettingHandlerTest_WhenCallsOnNotifyHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _toastSrvc.SetOnNotifyHandler(SetVariable);
        _toastSrvc.OnNotifyHandler(CommandEnum.Book, ToastStateEnum.Cancelled);

        // Assert
        Assert.Equal("Book => Cancelled", _variable);

        _toastSrvc.UnsetOnNotifyHandler(SetVariable);
    }

    [Fact]
    public void SettingHandlerTest_WhenDoesNotCallOnNotifyHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _toastSrvc.SetOnNotifyHandler(SetVariable);

        // Assert
        Assert.Equal("", _variable);

        _toastSrvc.UnsetOnNotifyHandler(SetVariable);
    }

    private void SetVariable(object? sender, ToastEventArgs args)
    {
        _variable = $"{args.Command.ToString()} => {args.State.ToString()}";
    }
}
