using System;
namespace Patterns.Observer
{
    public sealed class Signal<T>
    {
        // event는 외부에서 발행하거나 전체 구독 목록을 덮어쓰지 못하게 한다.
        public event Action<T>? Changed;
        public void Publish(T value) => Changed?.Invoke(value);
    }
}
