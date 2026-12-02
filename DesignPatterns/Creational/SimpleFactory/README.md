# Simple Factory

## 정의 (Definition)
**심플 팩토리(Simple Factory)는 전달받은 조건에 따라 생성할 객체를 결정하고, 객체 생성 로직을 한곳에 캡슐화하는 방식이다.**

## 목적 (Purpose)
호출자가 구체적인 생성자와 생성 절차를 직접 알 필요가 없도록 한다.

## 분류 (Category)
생성 기법(Creational Idiom). GoF 23개 패턴에는 포함되지 않는다. Factory Method는 하위 클래스의 재정의로 생성 결정을 위임한다는 점에서 다르다.

## 구조 (Structure)
```mermaid
classDiagram
    Client --> MonsterFactory
    MonsterFactory ..> IMonster : creates
    IMonster <|.. Orc
    IMonster <|.. Goblin
```

## 실행 흐름 (Execution Flow)
```mermaid
sequenceDiagram
    Client->>Factory: Create(Orc)
    Factory->>Orc: construct
    Factory-->>Client: IMonster
    Client->>Orc: Attack()
```

## Variants / Comparison
| 방식 | 결정 시점 | 확장 방법 | 제약 |
|---|---|---|---|
| Conditional | 런타임 | switch 수정 | 신규 종류마다 팩토리 수정 |
| Generic / Template | 컴파일 시 타입 지정 | 새 타입 정의 | 호출자가 구체 타입을 알아야 함 |
| Registry | 런타임 | 생성 함수 등록 | 등록 누락/중복 처리 필요 |
| Unity Prefab | 런타임 | Inspector에서 프리팹 연결 | Unity 메인 스레드, 객체 수명 관리 |

Generic과 Registry는 별도 GoF 패턴이 아닌 구현 변형이다. Registry는 팩토리 자체의 변경을 줄이지만 등록 구성은 변경해야 한다. Generic은 구체 타입 의존성을 제거하지 않는다.

## Usage
- [C++](Cpp/Standard/README.md)
- [C# Standard](CSharp/Standard/README.md)
- [Unity](CSharp/Unity/README.md)

## Constraints
팩토리가 객체를 생성할 뿐 재사용하거나 수명을 자동 관리하지 않는다. 등록형 팩토리는 설정 완료 후 조회하는 단일 스레드 사용을 전제로 한다. C++은 unique_ptr로 소유권을 반환한다. Unity에서는 MonoBehaviour를 new로 생성하지 않는다.

## References
- https://en.cppreference.com/w/cpp/memory/unique_ptr
- https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters
- https://docs.unity3d.com/ScriptReference/Object.Instantiate.html
