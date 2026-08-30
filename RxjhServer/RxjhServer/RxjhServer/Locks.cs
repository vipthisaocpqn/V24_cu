using System.Threading;

namespace xxjhServer;

public static class Locks
{
	public static void GetReadLock(ReaderWriterLockSlim locks)
	{
		bool flag = false;
		while (!flag)
		{
			flag = locks.TryEnterUpgradeableReadLock(1);
		}
	}

	public static void GetReadOnlyLock(ReaderWriterLockSlim locks)
	{
		bool flag = false;
		while (!flag)
		{
			flag = locks.TryEnterReadLock(1);
		}
	}

	public static void GetWriteLock(ReaderWriterLockSlim locks)
	{
		bool flag = false;
		while (!flag)
		{
			flag = locks.TryEnterWriteLock(1);
		}
	}

	// Nghiệp vụ: giải phóng khóa chỉ đọc sau khi hoàn tất truy cập dữ liệu.
	public static void ReleaseReadOnlyLock(ReaderWriterLockSlim locks)
	{
		if (locks.IsReadLockHeld)
		{
			locks.ExitReadLock();
		}
	}

	// Nghiệp vụ: giải phóng khóa đọc thường của luồng hiện tại.
	public static void ReleaseReadLock(ReaderWriterLockSlim locks)
	{
		if (locks.IsUpgradeableReadLockHeld)
		{
			locks.ExitUpgradeableReadLock();
		}
	}

	public static void ReleaseWriteLock(ReaderWriterLockSlim locks)
	{
		if (locks.IsWriteLockHeld)
		{
			locks.ExitWriteLock();
		}
	}

    public static ReaderWriterLockSlim GetLockInstance(LockRecursionPolicy recursionPolicy)
    {
        return new ReaderWriterLockSlim(recursionPolicy);
    }
}
