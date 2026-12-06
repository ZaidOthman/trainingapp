using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;

namespace TrainingApp.Services;

/// <summary>
/// Saves changes and turns low-level database errors into a friendly BusinessRuleException.
/// The real error is written to the log for developers.
/// </summary>
internal static class SaveHelper
{
    public static async Task SaveAsync(AppDbContext db, ILogger logger, string friendlyMessage)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database save failed. {FriendlyMessage}", friendlyMessage);
            throw new BusinessRuleException(friendlyMessage);
        }
    }
}
