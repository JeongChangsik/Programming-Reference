using System;
using System.Reflection;
using System.Threading;

public abstract class Singleton<T> where T : Singleton<T>
{
    // 닫힌 제네릭 타입별 static 필드는 독립적이다.
    // ExecutionAndPublication: 한 스레드만 초기화한다.
    // 객체 내부 상태까지 스레드 안전해지는 것은 아니다.
    private static readonly Lazy<T> instance =
        new Lazy<T>(CreateInstance, LazyThreadSafetyMode.ExecutionAndPublication);
    public static T Instance => instance.Value;
    protected Singleton() { }

    private static T CreateInstance()
    {
        // new() 제약은 public 생성자를 요구하므로 사용하지 않는다.
        // Reflection은 최초 생성에만 사용하며 AOT/트리밍에는 추가 대응이 필요하다.
        var constructors = typeof(T).GetConstructors(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (constructors.Length != 1 || !constructors[0].IsPrivate ||
            constructors[0].GetParameters().Length != 0)
            throw new InvalidOperationException("A single private parameterless constructor is required.");
        return (T)constructors[0].Invoke(null);
    }
}
