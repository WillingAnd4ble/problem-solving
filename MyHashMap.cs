

using System.Net.Quic;
using System.Runtime.CompilerServices;

public sealed class MyHashMap<TKey, TValue>
{
    private List<(TKey Key, TValue Value)>[] _buckets;
    private readonly Func<TKey, int> _hash;
    private int _count = 0;

    public MyHashMap(int capacity=100, Func<TKey, int>? hash=null)
    {
        _hash = hash ?? (k => EqualityComparer<TKey>.Default.GetHashCode(k));
        _buckets = new List<(TKey Key, TValue Value)>[capacity];
        for (int i = 0; i < capacity; i++)
        {
            _buckets[i] = new List<(TKey Key, TValue Value)>();
        }
    }
    public int Count => _count;
    public int Capacity => _buckets.Length;
    private int BucketIndex(TKey key) => _hash(key) % Capacity;

    public void Add(TKey key, TValue value)
    {
      if (TryGetValue(key, out _)) throw new ArgumentException($"Key {key} already exists");
      _buckets[BucketIndex(key)].Add((key, value));
      _count++;
       if (_count > Capacity * 0.75) Resize();
    }
    public TValue Retrieve(TKey key)
    {
        if (TryGetValue(key, out var value))
        {    return value;
        }else throw new ArgumentException($"Key {key} doesnt exist");
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        var bucket = _buckets[BucketIndex(key)];
        for(int i = 0; i < bucket.Count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
            {
                value = bucket[i].Value;
                return true;
            }
        }
        value = default!;
        return false;
    }
     private void Resize()
    {
        var old = _buckets;
        _buckets = new List<(TKey Key, TValue Value)>[_buckets.Length*2];
        for (int i = 0; i < _buckets.Length ; i++)
        {
            _buckets[i] = new List<(TKey Key, TValue Value)>();
        }
        foreach (var bucket in old)
        {
            foreach (var pair in bucket)
            {
                _buckets[BucketIndex(pair.Key)].Add((pair.Key, pair.Value));
            }
        }
    }
}