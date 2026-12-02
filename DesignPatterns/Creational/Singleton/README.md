# Singleton

## 정의 (Definition)

**싱글톤 패턴(Singleton Pattern)은 하나의 클래스에서 오직 하나의 인스턴스만 가지도록 보장하는 패턴이다.**

## 목적 (Purpose)

인스턴스의 중복 생성을 방지하고, 동일한 인스턴스에 접근할 수 있는 공통 접근점을 제공한다.

## 분류 (Category)

GoF 생성 패턴(Creational Pattern).

## 구현 방식 (Variants)

Unity Per-Scene은 싱글톤의 유일성 범위를 씬 단위로 확장한 변형이다. 여러 씬에 동일 클래스의 인스턴스가 존재할 수 있지만 각 씬에서는 하나만 허용한다.

| 구현 | 생성/등록 | 범위 |
|---|---|---|
| [C++](Cpp/Standard/) | 함수 내부 static | 타입별 |
| [C#](CSharp/Standard/) | Lazy<T> | 타입별 |
| [Unity Scene](CSharp/Unity/Scene/) | Awake | 로드된 씬 전체에서 타입별 하나, 소속 씬 언로드 시 파괴 |
| [Unity Persistent](CSharp/Unity/Persistent/) | Awake | 씬 전환 후 유지 |
| [Unity PerScene](CSharp/Unity/PerScene/) | Awake | 씬별 타입별 하나 |

## 구조 및 동작 흐름 (Structure & Flow)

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

## 주의사항 (Constraints)

전역 의존성, 테스트 격리, 객체 수명에 주의한다. 초기화 안전성과 내부 상태의 동시 접근 안전성은 별개다. Unity는 메인 스레드 전제다.
