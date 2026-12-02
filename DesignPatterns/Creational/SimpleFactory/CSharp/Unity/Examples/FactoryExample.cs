using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public sealed class FactoryExample : MonoBehaviour
    {
        [SerializeField] private MonsterFactory conditional;
        [SerializeField] private Orc orcPrefab;
        [SerializeField] private MonsterCatalog catalog;
        private void Start()
        {
            conditional.Create(MonsterType.Orc, Vector3.zero).Attack();
            PrefabFactory.Create(orcPrefab, Vector3.right).Attack();
            var registry = new MonsterRegistry();
            registry.Register(MonsterType.Orc, orcPrefab);
            registry.Create(MonsterType.Orc, Vector3.left).Attack();
            catalog.BuildRegistry().Create(MonsterType.Orc, Vector3.forward).Attack();
        }
    }
}
