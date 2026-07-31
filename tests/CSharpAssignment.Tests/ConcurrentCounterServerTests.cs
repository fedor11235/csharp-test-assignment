using CSharpAssignment.Concurrency;

namespace CSharpAssignment.Tests;

public sealed class ConcurrentCounterServerTests
{
    [Fact]
    public async Task AddToCount_IsSafeForParallelWriters()
    {
        const int writers = 100;
        const int incrementsPerWriter = 1000;
        var initialCount = ConcurrentCounterServer.GetCount();

        var tasks = Enumerable.Range(0, writers)
            .Select(_ => Task.Run(() =>
            {
                for (var index = 0; index < incrementsPerWriter; index++)
                {
                    ConcurrentCounterServer.AddToCount(1);
                }
            }));

        await Task.WhenAll(tasks);

        Assert.Equal(initialCount + (writers * incrementsPerWriter), ConcurrentCounterServer.GetCount());
    }
}

