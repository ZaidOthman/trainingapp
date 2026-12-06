using TrainingApp.Entities;

namespace TrainingApp.Models;

/// <summary>
/// Converts between Entities (shaped like the database tables)
/// and Models (shaped like the pages).
/// </summary>
public static class MappingExtensions
{
    // ---------- Product ----------
    public static ProductModel ToModel(this Product p) => new()
    {
        ProductID = p.ProductID,
        ProductName = p.ProductName,
        Price = p.Price,
        Quantity = p.Quantity,
        ProductCategoryID = p.ProductCategoryID,
        CategoryName = p.ProductCategory?.CategoryName
    };

    public static Product ToEntity(this ProductModel m) => new()
    {
        ProductName = m.ProductName,
        Price = m.Price,
        Quantity = m.Quantity,
        ProductCategoryID = m.ProductCategoryID
    };

    public static void ApplyTo(this ProductModel m, Product e)
    {
        e.ProductName = m.ProductName;
        e.Price = m.Price;
        e.Quantity = m.Quantity;
        e.ProductCategoryID = m.ProductCategoryID;
    }

    // ---------- Employee ----------
    public static EmployeeModel ToModel(this Employee e) => new()
    {
        EmployeeID = e.EmployeeID,
        FullName = e.FullName,
        Email = e.Email,
        HireDate = e.HireDate,
        GenderID = e.GenderID,
        GenderName = e.Gender?.GenderName
    };

    public static Employee ToEntity(this EmployeeModel m) => new()
    {
        FullName = m.FullName,
        Email = m.Email,
        HireDate = m.HireDate,
        GenderID = m.GenderID
    };

    public static void ApplyTo(this EmployeeModel m, Employee e)
    {
        e.FullName = m.FullName;
        e.Email = m.Email;
        e.HireDate = m.HireDate;
        e.GenderID = m.GenderID;
    }

    // ---------- User (password is handled separately by UserService) ----------
    public static UserModel ToModel(this User u) => new()
    {
        UserID = u.UserID,
        Username = u.Username,
        Email = u.Email,
        RoleID = u.RoleID,
        IsActive = u.IsActive,
        RoleName = u.Role?.RoleName
    };

    public static User ToEntity(this UserModel m) => new()
    {
        Username = m.Username,
        Email = m.Email,
        RoleID = m.RoleID,
        IsActive = m.IsActive
    };

    public static void ApplyTo(this UserModel m, User e)
    {
        e.Username = m.Username;
        e.Email = m.Email;
        e.RoleID = m.RoleID;
        e.IsActive = m.IsActive;
    }
}
