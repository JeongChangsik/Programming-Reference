# Unity
Common 및 모든 Variant를 Assets에 복사한다. Orc/Goblin 컴포넌트를 붙인 프리팹을 생성한다. MonsterFactory를 씬에 배치하고 프리팹을 연결한다. Create > Patterns > Simple Factory > Monster Catalog 에셋에 Orc 항목을 등록한다. FactoryExample의 세 필드를 연결하고 실행한다.
Conditional은 switch, Prefab은 Generic, Registry는 런타임 등록, ScriptableObject는 에셋 기반 등록 설정이다. ScriptableObject 자체가 몬스터 인스턴스는 아니다. 생성 객체의 Destroy는 호출자 또는 게임 수명 관리 시스템 책임이다.
