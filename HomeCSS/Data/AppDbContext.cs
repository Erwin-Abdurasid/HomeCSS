namespace HomeCSS.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public DbSet<HomeCareServiceModel> HomeCareServices { get; set; }
    public DbSet<Applicant> Applicants { get; set; }
    public DbSet<BookingModel> Bookings { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        HomeCareServices = Set<HomeCareServiceModel>();
        Applicants = Set<Applicant>();
        Bookings = Set<BookingModel>();
        Notifications = Set<Notification>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Applicant>(opt =>
            opt.Property(p => p.Price)
                .HasColumnType("decimal(18,2)"));

        base.OnModelCreating(builder);
    }
}
