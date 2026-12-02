# Observer

## 정의 (Definition)
**옵저버 패턴(Observer Pattern)은 객체 사이의 일대다 의존 관계를 정의하여, 관찰 대상의 상태가 변경되면 등록된 관찰자들에게 자동으로 알림을 전달하는 패턴이다.**

## 목적 (Purpose)
상태 변경의 발생과 후속 반응을 분리하여 발행자가 구체적인 구독자에 의존하지 않도록 한다.

## 분류 (Category)
GoF 행동 패턴(Behavioral Pattern).

## 구조 (Structure)
```mermaid
classDiagram
    Subject --> IObserver : subscribers
    IObserver <|.. HealthUI
    IObserver <|.. DamageLog
    Health --> Subject : publishes
```

## 실행 흐름
```mermaid
sequenceDiagram
    UI->>Subject: Subscribe
    Log->>Subject: Subscribe
    Health->>Subject: Publish(change)
    Subject->>UI: OnNotify(change)
    Subject->>Log: OnNotify(change)
    UI->>Subject: Unsubscribe
```

## 구현 비교
| 환경 | 방식 | 특징 |
|---|---|---|
| C++ | Generic interface + weak_ptr | 관찰자의 수명을 강제로 연장하지 않음 |
| C++ | Generic callback + RAII | 구독 토큰 소멸 시 자동 해제 |
| C# | Generic interface + IDisposable | 명시적 관찰 계약 |
| C# | Generic event + Action | 언어 자체의 이벤트 기능 |
| Unity | Generic event | 컴포넌트 간 직접 구독 |
| Unity | ScriptableObject event channel | 에셋을 통한 간접 연결 |

## Input & Contract Design
알림 데이터는 이벤트의 의미를 표현한다. 체력 변경에는 이전/현재 체력, 사망에는 사망 원인처럼 별도 payload 타입을 정의한다. 모든 이벤트를 하나의 거대한 데이터 구조로 통합하지 않는다. Generic은 알림 타입을 재사용하는 수단이며 서로 다른 이벤트 계약을 자동 호환하지 않는다.

Push 방식은 변경 데이터를 직접 전달한다. Pull 방식은 변경 사실을 알리고 관찰자가 상태를 조회한다. Push는 변경 시점의 스냅샷 전달에 유리하고 Pull은 필요한 정보만 조회할 수 있지만 조회 시점에 상태가 달라질 수 있다. 예제는 Push 방식이다.

## When to Use
체력 UI, 업적, 로그, 인벤토리 변경처럼 한 상태 변화에 여러 독립적인 반응이 필요할 때.

## When Not to Use
호출 대상이 하나로 고정되어 있고 직접 호출이 더 명확하거나, 반드시 실행 순서와 결과를 보장해야 하는 작업 흐름일 때.

## Trade-offs
구독자 추가 시 발행자 수정이 줄어드는 대신 실행 흐름 추적, 수명 관리, 예외 및 재진입 처리가 어려워진다. 알림 순서에 업무 로직을 의존시키지 않는다.

## Constraints
예제는 동기식 단일 스레드 알림이다. 스냅샷 순회로 구독 목록 변경에 따른 반복자 무효화를 피하지만 현재 발행의 스냅샷에 포함된 구독자는 해제 후에도 호출될 수 있다. 재진입은 중첩 발행을 발생시키며 순서를 보장하지 않는다. 예외는 호출자에게 전파되어 이후 구독자 실행을 중단할 수 있다. 스레드 안전성 및 비동기 큐는 별도 설계가 필요하다. C# 이벤트는 구독자를 강하게 참조하므로 해제가 필요하다.

Observer는 관찰 대상 또는 이벤트 소스에 구독하는 구조이며, Event Bus 기반 Publish/Subscribe는 중개자를 통한 간접 연결을 제공한다. ScriptableObject 채널은 후자에 가까운 변형이다.

## Usage
- [C++](Cpp/Standard/README.md)
- [C#](CSharp/Standard/README.md)
- [Unity](CSharp/Unity/README.md)
