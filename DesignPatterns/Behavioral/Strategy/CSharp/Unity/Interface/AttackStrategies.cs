namespace Patterns.Strategy.Unity
{
    public sealed class MeleeAttack : IStrategy<AttackInput, float>
    {
        public float Execute(AttackInput input) => input.Distance <= 2 ? input.Power : 0;
    }
    public sealed class RangedAttack : IStrategy<AttackInput, float>
    {
        public float Execute(AttackInput input) => input.Distance <= 10 ? input.Power * 0.8f : 0;
    }
}
