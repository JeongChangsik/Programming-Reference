using System;
using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    [CreateAssetMenu(menuName = "Patterns/Simple Factory/Monster Catalog")]
    public sealed class MonsterCatalog : ScriptableObject
    {
        [Serializable] private struct Entry { public MonsterType type; public Monster prefab; }
        [SerializeField] private Entry[] entries = Array.Empty<Entry>();
        // 에셋은 생성 설정만 보관한다. 런타임 인스턴스 상태는 보관하지 않는다.
        public MonsterRegistry BuildRegistry()
        {
            var registry = new MonsterRegistry();
            foreach (var entry in entries) registry.Register(entry.type, entry.prefab);
            return registry;
        }
    }
}
