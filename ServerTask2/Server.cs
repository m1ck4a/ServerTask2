public static class Server
{
    private static int _count;
    private static ReaderWriterLockSlim _locker = new ReaderWriterLockSlim();

    public static void AddToCount(int value)
    {
        _locker.EnterWriteLock();
        try
        {
            _count += value;
        }
        finally
        {
            _locker.ExitWriteLock(); 
        }
    }

    public static int GetCount()
    {
        _locker.EnterReadLock();
        try
        {
            return _count;
        }
        finally
        {
            _locker.ExitReadLock();
        }
    }
}