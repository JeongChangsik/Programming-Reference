using System;
namespace Patterns.Strategy.InputDesign
{
    public readonly record struct AttackRequest(float Power, float Distance);
    public sealed class ConfiguredAttack : IStrategy<AttackRequest, float>
    {
        private readonly float range, multiplier;
        public ConfiguredAttack(float range, float multiplier)
        {
            this.range = range;
            this.multiplier = multiplier;
        }
        // 고정 설정은 생성자에 두고 실행마다 달라지는 값만 입력받는다.
        public float Execute(AttackRequest input) =>
            input.Distance <= range ? input.Power * multiplier : 0;
    }

    public readonly record struct MeleeInput(float Power, float TargetDistance);
    public readonly record struct AreaInput(float Power, float Radius, float TargetDistance);
    public sealed class MeleeDamage : IStrategy<MeleeInput, float>
    {
        public float Execute(MeleeInput input) =>
            input.TargetDistance <= 2 ? input.Power : 0;
    }
    public sealed class AreaDamage : IStrategy<AreaInput, float>
    {
        // 반경이 매 실행마다 달라지는 경우에는 입력에서 제거하지 않는다.
        public float Execute(AreaInput input) =>
            input.TargetDistance <= input.Radius ? input.Power : 0;
    }
    public static class InputDesignExample
    {
        public static void Run()
        {
            var context = new StrategyContext<AttackRequest, float>(new ConfiguredAttack(2, 1));
            var request = new AttackRequest(100, 5);
            Console.WriteLine(context.Execute(request)); // 0
            context.SetStrategy(new ConfiguredAttack(10, 0.8f));
            Console.WriteLine(context.Execute(request)); // 80

            IStrategy<MeleeInput, float> melee = new MeleeDamage();
            IStrategy<AreaInput, float> area = new AreaDamage();
            Console.WriteLine(melee.Execute(new MeleeInput(100, 1))); // 100
            Console.WriteLine(area.Execute(new AreaInput(100, 6, 5))); // 100
            // melee = area; // 입력 계약이 달라 컴파일되지 않는다.
        }
    }
}
