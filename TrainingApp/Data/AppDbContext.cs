using Microsoft.EntityFrameworkCore;
using TrainingApp.Entities;

namespace TrainingApp.Data;

/// <summary>
/// The bridge between the C# entity classes and the SQL Server database (TrainingDB_Month4).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Sidebar> Sidebars => Set<Sidebar>();
    public DbSet<RoleSidebar> RoleSidebars => Set<RoleSidebar>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Gender> Genders => Set<Gender>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Role");
            e.Property(x => x.RoleName).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.RoleName).IsUnique();
        });

        modelBuilder.Entity<Sidebar>(e =>
        {
            e.ToTable("Sidebar");
            e.Property(x => x.Title).IsRequired().HasMaxLength(50);
            e.Property(x => x.ControllerName).IsRequired().HasMaxLength(50);
            e.Property(x => x.ActionName).IsRequired().HasMaxLength(50);
        });

        // Composite key: EF Core cannot infer it from attributes, so it is set here.
        modelBuilder.Entity<RoleSidebar>(e =>
        {
            e.ToTable("Role_Sidebar");
            e.HasKey(x => new { x.RoleID, x.SidebarID });

            e.HasOne(x => x.Role)
                .WithMany(r => r.RoleSidebars)
                .HasForeignKey(x => x.RoleID);

            e.HasOne(x => x.Sidebar)
                .WithMany(s => s.RoleSidebars)
                .HasForeignKey(x => x.SidebarID);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("User");
            e.Property(x => x.Username).IsRequired().HasMaxLength(50);
            e.Property(x => x.Email).IsRequired().HasMaxLength(100);
            e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(200);
            e.Property(x => x.PasswordSalt).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();

            e.HasOne(x => x.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(x => x.RoleID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Gender>(e =>
        {
            e.ToTable("Gender");
            e.Property(x => x.GenderName).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.ToTable("Employee");
            e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.GenderID);

            e.HasOne(x => x.Gender)
                .WithMany()
                .HasForeignKey(x => x.GenderID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductCategory>(e =>
        {
            e.ToTable("ProductCategory");
            e.Property(x => x.CategoryName).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("Product", t =>
            {
                t.HasCheckConstraint("CK_Product_Price", "[Price] >= 0");
                t.HasCheckConstraint("CK_Product_Quantity", "[Quantity] >= 0");
            });
            e.Property(x => x.ProductName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.HasIndex(x => x.ProductCategoryID);

            e.HasOne(x => x.ProductCategory)
                .WithMany()
                .HasForeignKey(x => x.ProductCategoryID)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
