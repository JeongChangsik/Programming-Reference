using System;
namespace Patterns.Strategy.Unity
{
    public interface IStrategy<in TInput, out TResult> { TResult Execute(TInput input); }
    public sealed class StrategyContext<TInput, TResult>
    {
        private IStrategy<TInput, TResult> strategy;
        public StrategyContext(IStrategy<TInput, TResult> value) =>
            strategy = value ?? throw new ArgumentNullException(nameof(value));
        public void SetStrategy(IStrategy<TInput, TResult> value) =>
            strategy = value ?? throw new ArgumentNullException(nameof(value));
        public TResult Execute(TInput input) => strategy.Execute(input);
    }
    public readonly struct AttackInput
    {
        public readonly float Power, Distance;
        public AttackInput(float power, float distance) { Power = power; Distance = distance; }
    }
}
