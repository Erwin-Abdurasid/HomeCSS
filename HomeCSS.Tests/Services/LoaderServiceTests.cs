using HomeCSS.Services;

namespace HomeCSS.Tests.Services;

public class LoaderServiceTests
{
    private readonly LoaderService _loadSrvc;
    private string _variable = "";

    public LoaderServiceTests()
    {
        _loadSrvc = new LoaderService();
    }

    [Fact]
    public void SettingLoadHandlerTest_WhenCallsOnLoadHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _loadSrvc.SetOnLoadHandler(SetLoadVariable);
        _loadSrvc.OnLoadHandler();

        // Assert
        Assert.Equal("Loading...", _variable);

        _loadSrvc.UnsetOnLoadHandler(SetLoadVariable);
    }

    [Fact]
    public void SettingLoadHandlerTest_WhenDoesNotCallOnLoadHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _loadSrvc.SetOnLoadHandler(SetLoadVariable);

        // Assert
        Assert.Equal("", _variable);

        _loadSrvc.UnsetOnLoadHandler(SetLoadVariable);
    }

    [Fact]
    public void SettingUnloadHandlerTest_WhenCallsOnUnloadHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _loadSrvc.SetOnUnloadHandler(SetUnloadVariable);
        _loadSrvc.OnUnloadHandler();

        // Assert
        Assert.Equal("Unloading...", _variable);

        _loadSrvc.UnsetOnUnloadHandler(SetUnloadVariable);
    }

    [Fact]
    public void SettingUnloadHandlerTest_WhenDoesNotCallOnUnloadHandler()
    {
        // Arrange
        _variable = "";

        // Act
        _loadSrvc.SetOnUnloadHandler(SetUnloadVariable);

        // Assert
        Assert.Equal("", _variable);

        _loadSrvc.UnsetOnUnloadHandler(SetUnloadVariable);
    }

    private void SetLoadVariable(object? sender, EventArgs args)
    {
        _variable = "Loading...";
    }

    private void SetUnloadVariable(object? sender, EventArgs args)
    {
        _variable = "Unloading...";
    }
}
