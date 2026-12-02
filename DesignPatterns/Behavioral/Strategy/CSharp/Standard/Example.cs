using System;
namespace Patterns.Strategy
{
    public readonly record struct AttackInput(float Power, float Distance);
    public sealed class MeleeAttack : IStrategy<AttackInput, float>
    {
        public float Execute(AttackInput input) => input.Distance <= 2 ? input.Power : 0;
    }
    public sealed class RangedAttack : IStrategy<AttackInput, float>
    {
        public float Execute(AttackInput input) => input.Distance <= 10 ? input.Power * 0.8f : 0;
    }
    public static class Example
    {
        public static void Main()
        {
            var input = new AttackInput(100, 5);
            var context = new StrategyContext<AttackInput, float>(new MeleeAttack());
            Console.WriteLine(context.Execute(input)); // 0
            context.SetStrategy(new RangedAttack());
            Console.WriteLine(context.Execute(input)); // 80
            var functional = new FunctionContext<AttackInput, float>(new MeleeAttack().Execute);
            functional.SetStrategy(new RangedAttack().Execute);
            Console.WriteLine(functional.Execute(input)); // 80
        }
    }
}
