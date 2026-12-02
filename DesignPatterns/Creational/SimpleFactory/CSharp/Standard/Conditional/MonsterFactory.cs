using System;
public static class MonsterFactory
{
    // 호출자는 인터페이스에 의존하지만 새 종류는 switch 수정이 필요하다.
    public static IMonster Create(MonsterType type) => type switch
    {
        MonsterType.Orc => new Orc(),
        MonsterType.Goblin => new Goblin(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
