#include "Common/AttackInput.h"
#include "Runtime/Strategy.h"
#include "Policy/PolicyContext.h"
#include "Functional/FunctionContext.h"
#include <cassert>
int main() {
    AttackInput input{100, 5};
    StrategyContext<AttackInput, float> context(
        std::make_unique<StrategyAdapter<AttackInput, float, MeleeAttack>>());
    assert(context.Execute(input) == 0);
    context.SetStrategy(std::make_unique<StrategyAdapter<AttackInput, float, RangedAttack>>());
    assert(context.Execute(input) == 80);
    PolicyContext<RangedAttack> policy;
    assert(policy.Execute(input) == 80);
    FunctionContext<AttackInput, float> function(MeleeAttack{});
    function.SetStrategy(RangedAttack{});
    assert(function.Execute(input) == 80);
}
