# Unity Variants
Common과 원하는 Variant의 스크립트를 Assets에 복사한다. 매니저와 예제는 각각 활성화된 전용 루트 GameObject에 추가한다.
Scene/Persistent는 타입별 하나, PerScene은 씬 handle별 하나다. 자동 생성하지 않는다. Awake 이전 및 런타임 생성 순서에 주의한다. 파생 Awake/OnDestroy 재정의 시 base 호출이 필요하다. Domain Reload 및 Scene Reload를 끄는 에디터 설정은 검증하지 않았으며 기본 Reload 설정을 전제로 한다.
근거: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
https://docs.unity3d.com/ScriptReference/Object.Destroy.html
https://docs.unity3d.com/Manual/ExecutionOrder.html
