using System;
namespace Patterns.Observer
{
    public readonly record struct HealthChanged(int Previous, int Current);
    public sealed class HealthUI : IObserver<HealthChanged>
    {
        public void OnNotify(HealthChanged value) => Console.WriteLine($"UI: {value.Current}");
    }
    public static class Example
    {
        public static void Main()
        {
            var subject = new Subject<HealthChanged>();
            using (subject.Subscribe(new HealthUI())) subject.Publish(new(100, 80));
            subject.Publish(new(80, 60)); // 구독 해제 후 출력 없음
            var signal = new Signal<HealthChanged>();
            Action<HealthChanged> log = value => Console.WriteLine($"Log: {value.Previous} -> {value.Current}");
            signal.Changed += log;
            signal.Publish(new(100, 80));
            signal.Changed -= log;
        }
    }
}
