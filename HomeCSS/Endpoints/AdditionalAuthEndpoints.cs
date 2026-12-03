namespace HomeCSS.Endpoints;

public static class AdditionalAuthEndpoints
{
    public static IEndpointConventionBuilder MapAdditionalAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        var group = endpoints.MapGroup("/account");

        group.MapPost("/logout",
            async (SignInManager<AppUser> SignInMngr) =>
        {
            await SignInMngr.SignOutAsync();
            return TypedResults.LocalRedirect("/");
        });

        return group;
    }
}
