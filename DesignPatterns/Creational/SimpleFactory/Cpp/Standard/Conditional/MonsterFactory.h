#pragma once
#include "../Monster.h"
#include <memory>
#include <stdexcept>
struct MonsterFactory {
    static std::unique_ptr<IMonster> Create(MonsterType type) {
        // 런타임 조건으로 타입을 결정한다. 새 종류 추가 시 switch 수정이 필요하다.
        // unique_ptr로 호출자에게 단독 소유권을 이전한다.
        switch (type) {
            case MonsterType::Orc: return std::make_unique<Orc>();
            case MonsterType::Goblin: return std::make_unique<Goblin>();
        }
        throw std::invalid_argument("Unknown monster type");
    }
};
