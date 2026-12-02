using System;
namespace Patterns.Strategy
{
    public sealed class FunctionContext<TInput, TResult>
    {
        private Func<TInput, TResult> strategy;
        public FunctionContext(Func<TInput, TResult> strategy) =>
            this.strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        // 단일 연산은 별도 전략 클래스 대신 delegate로 표현할 수 있다.
        public void SetStrategy(Func<TInput, TResult> value) =>
            strategy = value ?? throw new ArgumentNullException(nameof(value));
        public TResult Execute(TInput input) => strategy(input);
    }
}
