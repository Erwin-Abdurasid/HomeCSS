namespace HomeCSS;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddSignalR();

        builder.Services.AddResponseCompression(options =>
        {
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                ["application/octet-stream"]);
        });

        var connString = builder.Configuration.GetConnectionString("MainDB");

        if (connString != null)
        {
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connString));
        }
        else
        {
            builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("HomeCSS_DB"));
        }

        builder.Services.AddQuickGridEntityFrameworkAdapter();

        builder.Services.AddCascadingAuthenticationState();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = IdentityConstants.ApplicationScheme;
            options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
        })
        .AddIdentityCookies();

        builder.Services.AddAuthorization();

        builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
        builder.Services.AddScoped<CustomNavigationManager>();

        builder.Services.AddIdentityCore<AppUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        // Custom Repositories
        builder.Services.AddScoped<IHomeCareServiceRepository, HomeCareServiceRepository>();
        builder.Services.AddScoped<IHomeCareApplicantRepository, HomeCareApplicantRepository>();
        builder.Services.AddScoped<IServiceBookingRepository, ServiceBookingRepository>();
        builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

        // Custom Services
        builder.Services.AddScoped<IMarkupConverter, MarkupConverter>();
        builder.Services.AddScoped<IThemeProvider, ThemeProvider>();
        builder.Services.AddScoped<IToastService, ToastService>();
        builder.Services.AddScoped<ILoaderService, LoaderService>();
        builder.Services.AddScoped<IFormService, FormService>();
        builder.Services.AddScoped<IHomeCareServiceService, HomeCareServiceService>();
        builder.Services.AddScoped<IHomeCareApplicantService, HomeCareApplicantService>();
        builder.Services.AddScoped<IServiceBookingService, ServiceBookingService>();
        builder.Services.AddScoped<ITransactionService, TransactionService>();

        var app = builder.Build();

        app.UseResponseCompression();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseAntiforgery();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.MapHub<TransactionHub>("/transactionhub");

        // Custom Endpoints for Auth
        app.MapAdditionalAuthEndpoints();

        // Seeding Data
        if (app.Environment.IsProduction())
        {
            await app.Seed();
        }
        else
        {
            await app.Seed("Development");
        }

        app.Run();
    }
}
