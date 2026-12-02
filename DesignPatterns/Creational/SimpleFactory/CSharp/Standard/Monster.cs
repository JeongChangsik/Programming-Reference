using System;
public enum MonsterType { Orc, Goblin }
public interface IMonster { void Attack(); }
public sealed class Orc : IMonster { public void Attack() => Console.WriteLine("Orc attack"); }
public sealed class Goblin : IMonster { public void Attack() => Console.WriteLine("Goblin attack"); }
