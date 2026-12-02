# Strategy (Policy)

## 정의 (Definition)
**전략 패턴(Strategy Pattern, Policy Pattern)은 동일한 목적을 수행하는 여러 알고리즘을 각각 캡슐화하고, 사용하는 객체의 변경 없이 서로 교체할 수 있도록 하는 패턴이다.**

## 목적 (Purpose)
행동의 구현과 사용을 분리하여 조건 분기 및 알고리즘 변경의 영향을 줄인다.

## 분류 (Category)
GoF 행동 패턴(Behavioral Pattern). C++의 Policy-based Design은 컴파일 타임 전략 선택에 활용되는 관련 기법이다.

## 구조 (Structure)
Context는 Strategy를 사용하고 ConcreteStrategy는 알고리즘을 구현한다.

```mermaid
classDiagram
    CombatContext --> IAttackStrategy
    IAttackStrategy <|.. MeleeAttack
    IAttackStrategy <|.. RangedAttack
```

## 실행 흐름 (Execution Flow)
```mermaid
sequenceDiagram
    Client->>Context: SetStrategy(ranged)
    Client->>Context: Execute(input)
    Context->>Strategy: Execute(input)
    Strategy-->>Context: result
    Context-->>Client: result
```

## Variants / Comparison
| 환경 | 구현 | 선택 시점 | 특징 |
|---|---|---|---|
| C++ | Generic interface + unique_ptr | 런타임 | 소유권 명시, 가상 호출 |
| C++ | Template Policy | 컴파일 타임 | 가상 호출 불필요, 타입별 인스턴스화 |
| C++ | std::function | 런타임 | 함수/람다 주입 |
| C# | Generic interface | 런타임 | 명시적 계약 |
| C# | Func | 런타임 | 간단한 함수 주입 |
| Unity | Generic interface | 런타임 | 일반 C# 객체로 행동 분리 |
| Unity | ScriptableObject | 런타임 | Inspector에서 전략 에셋 선택 |

## Input & Contract Design
Generic 재사용성과 전략 교체 가능성은 별개다. 공통 실행 데이터, 전략별 설정, 의존성 및 개별 실행 입력을 구분한다. 자세한 설계 기준과 Fat Context, 전략 조합 사례는 [Input Design](InputDesign.md)을 참고한다.

## Usage
- [C++](Cpp/Standard/README.md)
- [C#](CSharp/Standard/README.md)
- [Unity](CSharp/Unity/README.md)

## When to Use
공격, 이동, 경로 탐색, 할인 계산 등 같은 계약을 만족하는 알고리즘이 여러 개이고 독립적으로 변경되거나 교체되어야 할 때.

## When Not to Use
행동이 하나뿐이거나 간단하고 안정적인 조건문으로 충분할 때. 서로 다른 행동에 억지로 공통 인터페이스를 적용하지 않는다.

## Trade-offs
전략별 변경과 테스트가 쉬워지는 대신 클래스 또는 함수 객체 수, 설정 비용, 간접 호출이 증가할 수 있다. 전략 선택 책임은 호출자 또는 별도 선택 정책에 남는다.

## Constraints
전략 교체와 실행의 동시 접근은 별도 동기화가 필요하다. Unity 에셋은 공유되므로 캐릭터별 상태를 ScriptableObject에 저장하지 않는다. 예제는 피해량 계산만 수행하며 실제 전투, 물리, 네트워크 처리는 포함하지 않는다.

## References
- https://en.cppreference.com/w/cpp/utility/functional/function
- https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/
- https://docs.unity3d.com/Manual/class-ScriptableObject.html
