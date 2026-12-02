# Singleton
타입별 인스턴스를 하나로 제한하고 공통 접근점을 제공하는 생성 패턴이다. 전역 의존성, 테스트 격리, 객체 수명에 주의한다.

| 구현 | 생성/등록 | 범위 |
|---|---|---|
| [C++](Cpp/Standard/) | 함수 내부 static | 타입별 |
| [C#](CSharp/Standard/) | Lazy<T> | 타입별 |
| [Unity Scene](CSharp/Unity/Scene/) | Awake | 로드된 씬 전체에서 타입별 하나, 소속 씬 언로드 시 파괴 |
| [Unity Persistent](CSharp/Unity/Persistent/) | Awake | 씬 전환 후 유지 |
| [Unity PerScene](CSharp/Unity/PerScene/) | Awake | 씬별 타입별 하나 |

```mermaid
classDiagram
    Singleton~T~ <|-- GameManager
    Client --> GameManager : Instance
```
```mermaid
sequenceDiagram
    Client->>Singleton: Instance
    Singleton->>Singleton: 최초 초기화 또는 기존 참조 조회
    Singleton-->>Client: 동일 객체
```

초기화 안전성과 내부 상태의 동시 접근 안전성은 별개다. Unity는 메인 스레드 전제다.
