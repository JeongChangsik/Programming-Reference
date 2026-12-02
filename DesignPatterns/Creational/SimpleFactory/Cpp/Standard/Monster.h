#pragma once
#include <iostream>
enum class MonsterType { Orc, Goblin };
struct IMonster {
    // 기반 포인터로 파괴하므로 가상 소멸자가 필요하다.
    virtual ~IMonster() = default;
    virtual void Attack() const = 0;
};
struct Orc final : IMonster {
    void Attack() const override { std::cout << "Orc attack\n"; }
};
struct Goblin final : IMonster {
    void Attack() const override { std::cout << "Goblin attack\n"; }
};
