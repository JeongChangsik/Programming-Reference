#include "Conditional/MonsterFactory.h"
#include "Generic/Factory.h"
#include "Registry/Factory.h"
int main() {
    MonsterFactory::Create(MonsterType::Orc)->Attack();
    Factory<IMonster>::Create<Goblin>()->Attack();
    RegistryFactory<MonsterType, IMonster> registry;
    registry.Register(MonsterType::Orc, [] { return std::make_unique<Orc>(); });
    registry.Create(MonsterType::Orc)->Attack();
}
