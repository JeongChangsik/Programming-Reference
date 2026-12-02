# Unity
폴더 전체를 Assets에 복사하고 Create > Patterns > Strategy에서 Melee/Ranged 에셋을 만든다. CombatExample 컴포넌트에 두 에셋을 연결한다. 기본 설정에서는 0, 80, 0, 80이 출력된다. 에셋은 실행 중 파괴하지 않는 것을 전제로 한다. 일반 C# 전략은 new로 생성하고 ScriptableObject는 에셋으로 관리한다.
