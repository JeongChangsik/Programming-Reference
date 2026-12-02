using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public sealed class Orc : Monster { public override void Attack() => Debug.Log("Orc attack"); }
}
