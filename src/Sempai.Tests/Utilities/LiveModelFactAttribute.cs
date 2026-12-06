using Xunit;

namespace Sempai.Tests.Utilities;

public sealed class LiveModelFactAttribute : FactAttribute
{
    public LiveModelFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SEMPAI_RUN_LIVE_TESTS") != "1")
            Skip = "Requires a configured live model; set SEMPAI_RUN_LIVE_TESTS=1 to run.";
    }
}
