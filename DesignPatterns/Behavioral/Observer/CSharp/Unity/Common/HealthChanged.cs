namespace Patterns.Observer.Unity
{
    public readonly struct HealthChanged
    {
        public readonly int Previous, Current;
        public HealthChanged(int previous, int current) { Previous = previous; Current = current; }
    }
}
