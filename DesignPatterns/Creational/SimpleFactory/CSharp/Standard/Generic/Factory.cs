public static class Factory<TBase> where TBase : class
{
    // new()는 public 기본 생성자를 요구한다. Reflection 없이 타입 안전하게 생성한다.
    public static TBase Create<T>() where T : TBase, new() => new T();
}
