public static class Example
{
    public static void Main()
    {
        MonsterFactory.Create(MonsterType.Orc).Attack();
        Factory<IMonster>.Create<Goblin>().Attack();
        var registry = new RegistryFactory<MonsterType, IMonster>();
        registry.Register(MonsterType.Orc, () => new Orc());
        registry.Create(MonsterType.Orc).Attack();
    }
}
