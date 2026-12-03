namespace HomeCSS.Services.Auth;

public class CustomNavigationManager
{
    private readonly NavigationManager _navMngr;

    public CustomNavigationManager(NavigationManager navMngr)
    {
        _navMngr = navMngr;
    }

    [DoesNotReturn]
    public void RedirectTo(string? uri)
    {
        uri ??= "";

        // Prevent open redirects.
        if (!Uri.IsWellFormedUriString(uri, UriKind.Relative))
        {
            uri = _navMngr.ToBaseRelativePath(uri);
        }

        _navMngr.NavigateTo(uri);
        throw new Exception();
    }
}
