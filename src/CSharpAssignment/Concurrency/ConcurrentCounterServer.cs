using System.Threading;

namespace CSharpAssignment.Concurrency;

public static class ConcurrentCounterServer
{
    private static readonly ReaderWriterLockSlim Gate = new(LockRecursionPolicy.NoRecursion);
    private static int _count;

    public static int GetCount()
    {
        Gate.EnterReadLock();

        try
        {
            return _count;
        }
        finally
        {
            Gate.ExitReadLock();
        }
    }

    public static void AddToCount(int value)
    {
        Gate.EnterWriteLock();

        try
        {
            _count = checked(_count + value);
        }
        finally
        {
            Gate.ExitWriteLock();
        }
    }
}

