using System.Threading;

namespace xxjhServer
{
    public class ReadLock : BaseLock
    {
        public ReadLock(ReaderWriterLockSlim locks)
          : base(locks)
        {
            Locks.GetReadLock(this._Locks);
        }

        public override void Dispose() => Locks.ReleaseReadLock(this._Locks);
    }
}
