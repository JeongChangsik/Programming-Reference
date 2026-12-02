using System;
using System.Collections.Generic;
public sealed class RegistryFactory<TKey, TBase> where TKey : notnull where TBase : class
{
    private readonly Dictionary<TKey, Func<TBase>> creators = new();
    // 등록은 구성 단계에서 수행한다. Dictionary의 동시 수정은 안전하지 않다.
    public void Register(TKey key, Func<TBase> creator)
    {
        if (creator == null) throw new ArgumentNullException(nameof(creator));
        creators.Add(key, creator);
    }
    public TBase Create(TKey key) => creators[key]() ??
        throw new InvalidOperationException("Creator returned null");
}
