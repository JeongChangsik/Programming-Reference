using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public enum MonsterType { Orc, Goblin }
    public abstract class Monster : MonoBehaviour { public abstract void Attack(); }
}
