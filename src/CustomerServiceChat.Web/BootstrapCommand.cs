using System.Text.Json;
using CustomerServiceChat.Sql.Identity;

namespace CustomerServiceChat.Web;

public static class BootstrapCommand
{
    public static async Task<int> RunAsync(Stream input, bool development)
    {
        if (!development) return 1;
        try
        {
            var staff = await JsonSerializer.DeserializeAsync<StaffBootstrap>(input);
            if (staff is null) return 1;
            await staff.ExecuteAsync();
            return 0;
        }
        catch (Exception)
        {
            // Configuration and SQL errors may contain credentials or identifying details.
            return 1;
        }
    }
}
