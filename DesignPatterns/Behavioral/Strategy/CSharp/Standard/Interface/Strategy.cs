using System;
namespace Patterns.Strategy
{
    public interface IStrategy<in TInput, out TResult>
    {
        TResult Execute(TInput input);
    }
    public sealed class StrategyContext<TInput, TResult>
    {
        private IStrategy<TInput, TResult> strategy;
        public StrategyContext(IStrategy<TInput, TResult> strategy) =>
            this.strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        // Context를 변경하지 않고 같은 계약의 알고리즘을 교체한다.
        public void SetStrategy(IStrategy<TInput, TResult> value) =>
            strategy = value ?? throw new ArgumentNullException(nameof(value));
        public TResult Execute(TInput input) => strategy.Execute(input);
    }
}
