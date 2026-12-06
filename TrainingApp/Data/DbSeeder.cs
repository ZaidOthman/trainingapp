using Microsoft.EntityFrameworkCore;
using TrainingApp.Entities;
using TrainingApp.Services;

namespace TrainingApp.Data;

/// <summary>
/// Fills an empty database with starter data (roles, menu, demo users, sample products).
/// Safe to run many times: each block only runs when its table is empty.
/// DEMO ONLY: change the seeded passwords before using this anywhere real.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordService passwords)
    {
        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { RoleName = "Admin" },
                new Role { RoleName = "Manager" },
                new Role { RoleName = "Staff" });
        }

        if (!await db.Genders.AnyAsync())
        {
            db.Genders.AddRange(
                new Gender { GenderName = "Male" },
                new Gender { GenderName = "Female" });
        }

        if (!await db.ProductCategories.AnyAsync())
        {
            db.ProductCategories.AddRange(
                new ProductCategory { CategoryName = "Electronics" },
                new ProductCategory { CategoryName = "Office Supplies" },
                new ProductCategory { CategoryName = "Furniture" });
        }

        if (!await db.Sidebars.AnyAsync())
        {
            db.Sidebars.AddRange(
                new Sidebar { Title = "Dashboard", ControllerName = "Home", ActionName = "Index", DisplayOrder = 1 },
                new Sidebar { Title = "Products", ControllerName = "Products", ActionName = "Index", DisplayOrder = 2 },
                new Sidebar { Title = "Employees", ControllerName = "Employees", ActionName = "Index", DisplayOrder = 3 },
                new Sidebar { Title = "Users", ControllerName = "Users", ActionName = "Index", DisplayOrder = 4 });
        }

        await db.SaveChangesAsync();

        if (!await db.RoleSidebars.AnyAsync())
        {
            var roles = await db.Roles.ToDictionaryAsync(r => r.RoleName);
            var menu = await db.Sidebars.ToDictionaryAsync(s => s.Title);

            // Which role may see which menu link (this is the Role_Sidebar many-to-many table).
            var permissions = new Dictionary<string, string[]>
            {
                ["Admin"] = new[] { "Dashboard", "Products", "Employees", "Users" },
                ["Manager"] = new[] { "Dashboard", "Products", "Employees" },
                ["Staff"] = new[] { "Dashboard", "Products" }
            };

            foreach (var (roleName, titles) in permissions)
            {
                foreach (var title in titles)
                {
                    db.RoleSidebars.Add(new RoleSidebar
                    {
                        RoleID = roles[roleName].RoleID,
                        SidebarID = menu[title].SidebarID
                    });
                }
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var roles = await db.Roles.ToDictionaryAsync(r => r.RoleName);

            AddUser(db, passwords, "admin", "admin@gcesoft.test", "Admin@123", roles["Admin"].RoleID);
            AddUser(db, passwords, "manager", "manager@gcesoft.test", "Manager@123", roles["Manager"].RoleID);
            AddUser(db, passwords, "staff", "staff@gcesoft.test", "Staff@123", roles["Staff"].RoleID);
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var cats = await db.ProductCategories.ToDictionaryAsync(c => c.CategoryName);

            db.Products.AddRange(
                new Product { ProductName = "Laptop 15 inch", Price = 650.00m, Quantity = 12, ProductCategoryID = cats["Electronics"].ProductCategoryID },
                new Product { ProductName = "Wireless Mouse", Price = 12.50m, Quantity = 40, ProductCategoryID = cats["Electronics"].ProductCategoryID },
                new Product { ProductName = "A4 Paper Box", Price = 8.75m, Quantity = 6, ProductCategoryID = cats["Office Supplies"].ProductCategoryID },
                new Product { ProductName = "Stapler", Price = 3.20m, Quantity = 25, ProductCategoryID = cats["Office Supplies"].ProductCategoryID },
                new Product { ProductName = "Office Chair", Price = 95.00m, Quantity = 4, ProductCategoryID = cats["Furniture"].ProductCategoryID },
                new Product { ProductName = "Standing Desk", Price = 280.00m, Quantity = 9, ProductCategoryID = cats["Furniture"].ProductCategoryID });
        }

        if (!await db.Employees.AnyAsync())
        {
            var genders = await db.Genders.ToDictionaryAsync(g => g.GenderName);

            db.Employees.AddRange(
                new Employee { FullName = "Sara Haddad", Email = "sara.haddad@gcesoft.test", HireDate = new DateTime(2022, 3, 1), GenderID = genders["Female"].GenderID },
                new Employee { FullName = "Omar Khalil", Email = "omar.khalil@gcesoft.test", HireDate = new DateTime(2023, 9, 15), GenderID = genders["Male"].GenderID });
        }

        await db.SaveChangesAsync();
    }

    private static void AddUser(AppDbContext db, IPasswordService passwords, string username, string email, string password, int roleId)
    {
        var (hash, salt) = passwords.HashPassword(password);
        db.Users.Add(new User
        {
            Username = username,
            Email = email,
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleID = roleId,
            IsActive = true
        });
    }
}
