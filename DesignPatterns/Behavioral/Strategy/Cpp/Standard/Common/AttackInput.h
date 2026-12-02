#pragma once
struct AttackInput { float power; float distance; };
struct MeleeAttack {
    float operator()(const AttackInput& input) const {
        return input.distance <= 2.0f ? input.power : 0.0f;
    }
};
struct RangedAttack {
    float operator()(const AttackInput& input) const {
        return input.distance <= 10.0f ? input.power * 0.8f : 0.0f;
    }
};
