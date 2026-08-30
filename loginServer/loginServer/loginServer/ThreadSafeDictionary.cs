using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace loginServer
{
	[Serializable]
	public class ThreadSafeDictionary<TKey, TValue> : IThreadSafeDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDisposable
	{
		private IDictionary<TKey, TValue> dict = new Dictionary<TKey, TValue>();

		[NonSerialized]
		private ReaderWriterLockSlim dictionaryLock = Locks.GetLockInstance(LockRecursionPolicy.NoRecursion);

		public virtual TValue this[TKey key]
		{
			get
			{
				using (new ReadOnlyLock(dictionaryLock))
				{
					return dict[key];
				}
			}
			set
			{
				using (new WriteLock(dictionaryLock))
				{
					dict[key] = value;
				}
			}
		}

		public virtual ICollection<TKey> Keys
		{
			get
			{
				using (new ReadOnlyLock(dictionaryLock))
				{
					return new List<TKey>(dict.Keys);
				}
			}
		}

		public virtual ICollection<TValue> Values
		{
			get
			{
				using (new ReadOnlyLock(dictionaryLock))
				{
					return new List<TValue>(dict.Values);
				}
			}
		}

		public virtual int Count
		{
			get
			{
				using (new ReadOnlyLock(dictionaryLock))
				{
					return dict.Count;
				}
			}
		}

		public virtual bool IsReadOnly
		{
			get
			{
				using (new ReadOnlyLock(dictionaryLock))
				{
					return dict.IsReadOnly;
				}
			}
		}

	// Giải phóng tài nguyên đồng bộ hóa của dictionary dùng chung.
	// Giải phóng khóa dùng để bảo vệ dictionary dùng chung.
	public void Dispose()
		{
			if (dictionaryLock != null)
			{
				dictionaryLock.Dispose();
				dictionaryLock = null;
			}
			if (dict != null)
			{
				dict.Clear();
				dict = null;
			}
		}

	// Xóa key an toàn trong vùng bảo vệ đồng thời.
	// Xóa một khóa dưới cơ chế khóa ghi an toàn.
	public void RemoveSafe(TKey key)
		{
			using (new ReadLock(dictionaryLock))
			{
				if (dict.ContainsKey(key))
				{
					using (new WriteLock(dictionaryLock))
					{
						dict.Remove(key);
						return;
					}
				}
			}
		}

	// Gộp hoặc cập nhật giá trị key an toàn giữa các thread.
	// Cập nhật hoặc thêm giá trị dưới cơ chế khóa ghi an toàn.
	public void MergeSafe(TKey key, TValue newValue)
		{
			using (new WriteLock(dictionaryLock))
			{
				if (dict.ContainsKey(key))
				{
					dict.Remove(key);
				}
				dict.Add(key, newValue);
			}
		}

	// Xóa giá trị theo key khỏi dictionary thread-safe.
	// Xóa giá trị theo khóa và trả về kết quả thao tác.
	public virtual bool Remove(TKey key)
		{
			using (new WriteLock(dictionaryLock))
			{
				return dict.Remove(key);
			}
		}

	// Kiểm tra key có tồn tại trong dictionary dùng chung.
	// Kiểm tra dictionary có chứa khóa được yêu cầu hay không.
	public virtual bool ContainsKey(TKey key)
		{
			using (new ReadOnlyLock(dictionaryLock))
			{
				return dict.ContainsKey(key);
			}
		}

	// Đọc giá trị theo key mà không làm gián đoạn truy cập đồng thời.
	// Đọc giá trị theo khóa mà không phá vỡ trạng thái thread-safe.
	public virtual bool TryGetValue(TKey key, out TValue value)
		{
			using (new ReadOnlyLock(dictionaryLock))
			{
				return dict.TryGetValue(key, out value);
			}
		}

		// Xóa toàn bộ phần tử đang được bảo vệ trong dictionary.
		public virtual void Clear()
		{
			using (new WriteLock(dictionaryLock))
			{
				dict.Clear();
			}
		}

		// Kiểm tra dictionary có chứa đúng cặp khóa và giá trị hay không.
		public virtual bool Contains(KeyValuePair<TKey, TValue> item)
		{
			using (new ReadOnlyLock(dictionaryLock))
			{
				return dict.Contains(item);
			}
		}

		// Thêm một cặp khóa và giá trị dưới khóa ghi an toàn.
		public virtual void Add(KeyValuePair<TKey, TValue> item)
		{
			using (new WriteLock(dictionaryLock))
			{
				dict.Add(item);
			}
		}

		// Thêm giá trị theo khóa dưới khóa ghi an toàn.
		public virtual void Add(TKey key, TValue value)
		{
			using (new WriteLock(dictionaryLock))
			{
				dict.Add(key, value);
			}
		}

		// Xóa đúng cặp khóa và giá trị dưới khóa ghi an toàn.
		public virtual bool Remove(KeyValuePair<TKey, TValue> item)
		{
			using (new WriteLock(dictionaryLock))
			{
				return dict.Remove(item);
			}
		}

		// Sao chép snapshot phần tử sang mảng đích dưới khóa đọc.
		public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			using (new ReadOnlyLock(dictionaryLock))
			{
				dict.CopyTo(array, arrayIndex);
			}
		}

		// Từ chối enumerate trực tiếp để bảo vệ tính nhất quán concurrent.
		public virtual IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}
	}
}
