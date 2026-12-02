using System;
using System.Collections.Generic;
namespace Patterns.Observer
{
    public interface IObserver<in T> { void OnNotify(T value); }
    public sealed class Subject<T>
    {
        private readonly List<Subscription> subscriptions = new();
        public IDisposable Subscribe(IObserver<T> observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            var token = new Subscription(this, observer);
            subscriptions.Add(token);
            return token;
        }
        public void Publish(T value)
        {
            // 구독 변경 중에도 현재 알림 순회를 유지한다.
            foreach (var token in subscriptions.ToArray()) token.Observer.OnNotify(value);
        }
        private sealed class Subscription : IDisposable
        {
            private Subject<T>? owner;
            public IObserver<T> Observer { get; }
            public Subscription(Subject<T> owner, IObserver<T> observer)
            { this.owner = owner; Observer = observer; }
            public void Dispose()
            {
                owner?.subscriptions.Remove(this);
                owner = null;
            }
        }
    }
}
