using Microsoft.EntityFrameworkCore;
using TrainingApp.Data;
using TrainingApp.Services;

namespace TrainingApp.Tests;

/// <summary>Creates a fresh in-memory database for each test, so tests never affect each other.</summary>
internal static class TestDb
{
    public static AppDbContext CreateEmpty()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    public static async Task<AppDbContext> CreateSeededAsync()
    {
        var db = CreateEmpty();
        await DbSeeder.SeedAsync(db, new PasswordService());
        return db;
    }
}
