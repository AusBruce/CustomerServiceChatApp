using API.Data;

namespace API;

public static class StartupGate
{
    public static Task<int> ReadyAsync(Func<Task> check, Action serve, Action<string> report) =>
        RunAsync(check, null, _ => throw new InvalidOperationException(), serve, report);

    public static async Task<int> RunAsync(Func<Task> initialise, DevelopmentSeed? seed,
        Func<DevelopmentSeed, Task> provision, Action serve, Action<string> report)
    {
        try
        {
            await initialise();
            if (seed is not null)
                await provision(seed);
        }
        catch (SeedFailure failure)
        {
            report(failure.Message);
            return 1;
        }
        catch (Exception)
        {
            report("Database initialisation failed. Check configuration and database availability.");
            return 1;
        }

        serve();
        return 0;
    }
}
