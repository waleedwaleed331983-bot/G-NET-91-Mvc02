using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public class GymDataSeeding
    {
        public static async Task SeedAsync(MyContextClass context, string seedFolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await context.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJSONFile<Plan>("", seedFolderPath);
                    if (plans.Count > 0)
                    {
                        context.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count}");
                    }


                }
                if (context.ChangeTracker.HasChanges())
                {
                    await context.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Can not seeded data");
                throw;
            }
        }

        private static List<T> LoadDataFromJSONFile<T>(string fileName, string folderName)
        {
            var filePath = Path.Combine(folderName, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seed file is not found.");
            }

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
