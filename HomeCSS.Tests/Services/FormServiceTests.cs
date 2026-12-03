using HomeCSS.Services;

namespace HomeCSS.Tests.Services;

public class FormServiceTests
{
    private readonly FormService _formSrvc;
    private string _variable = "Closed Form!";

    public FormServiceTests()
    {
        _formSrvc = new FormService();
    }

    [Fact]
    public void SettingHandlerTest_WhenCallsOnFormOpenHandler()
    {
        // Arrange
        _variable = "Closed Form!";

        // Act
        _formSrvc.SetOnFormOpenHandler(SetVariable);
        _formSrvc.OnFormOpenHandler();

        // Assert
        Assert.Equal("Form is Open!", _variable);

        _formSrvc.UnsetOnFormOpenHandler(SetVariable);
    }

    [Fact]
    public void SettingHandlerTest_WhenDoesNotCallOnFormOpenHandler()
    {
        // Arrange
        _variable = "Closed Form!";

        // Act
        _formSrvc.SetOnFormOpenHandler(SetVariable);

        // Assert
        Assert.Equal("Closed Form!", _variable);

        _formSrvc.UnsetOnFormOpenHandler(SetVariable);
    }

    private void SetVariable(object? sender, EventArgs args)
    {
        _variable = "Form is Open!";
    }
}