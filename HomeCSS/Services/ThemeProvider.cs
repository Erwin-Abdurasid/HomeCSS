namespace HomeCSS.Services;

public class ThemeProvider : IThemeProvider
{
    public string ThemeBgClassProvider(ThemeColorMode themeBg)
    {
        return themeBg == ThemeColorMode.Light ?
            "light" :
            "dark";
    }
}
