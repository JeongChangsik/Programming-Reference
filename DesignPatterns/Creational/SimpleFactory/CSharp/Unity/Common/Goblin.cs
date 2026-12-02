using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public sealed class Goblin : Monster { public override void Attack() => Debug.Log("Goblin attack"); }
}
