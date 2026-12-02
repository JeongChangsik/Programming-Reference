# 전략의 입력 및 계약 설계 (Input & Contract Design)

## 1. Generic과 교체 가능성
Generic은 패턴 구조를 여러 도메인에서 재사용하고 입력/결과 타입을 검사하기 위한 수단이다. Strategy의 핵심은 동일한 의미적 계약을 만족하는 알고리즘의 교체다. Generic 자체가 서로 다른 입력 타입을 호환시키지는 않는다.

| 계약 | 교체 가능한 전략 |
|---|---|
| IStrategy<PathfindingInput, PathResult> | A*, Dijkstra (동일한 그래프 및 경로 계약을 만족할 때) |
| IStrategy<SortingInput, SortingResult> | QuickSort, MergeSort (안정성 등 요구 조건 충족 시) |
| IStrategy<DamageInput, DamageResult> | 동일 피해 계산 계약을 만족하는 전략 |

A*와 이진 탐색처럼 목적이 다른 알고리즘은 인터페이스 정의를 재사용할 수 있지만 동일 Context에서 교체할 이유는 없다. C#의 in/out 변성은 참조 타입의 호환 가능한 변환에 한정되며 임의의 입력 타입을 호환시키지 않는다. C++ 템플릿도 서로 다른 구체화 타입을 자동으로 호환시키지 않는다.

## 2. Fat Context 문제
근거리 공격에 대상이 필요하고 광역 공격에 중심 좌표와 반경이 필요하다면 모든 값을 하나의 입력에 넣는 방식은 미사용 필드, 잘못된 조합, 필수 값 누락 및 신규 전략 추가 시 공통 타입 변경을 유발할 수 있다. 작은 공통 입력에 선택적 값이 소수 존재하는 것 자체는 문제가 아니며, 유효성 규칙이 명확한지가 중요하다.

## 3. 데이터의 성격에 따른 분리
| 데이터 | 위치 | 예시 |
|---|---|---|
| 공통 실행 데이터 | Execute 입력 | 시작점, 목적지 |
| 전략 설정 | 생성자 / ScriptableObject | 고정 공격 반경, 배율 |
| 전략 의존성 | 생성자 주입 | 휴리스틱, 대상 탐색 서비스 |
| 전략별 실행 데이터 | 개별 입력 타입 | 매 공격마다 지정하는 대상, 중심 좌표, 동적 반경 |
| 실행 결과 | TResult | 피해량, 경로 |

실행마다 바뀌는 값을 고정 설정으로 옮겨서는 안 된다. 공유 ScriptableObject에는 캐릭터별 가변 상태를 저장하지 않는다.

## 4. 동일 계약 + 전략별 설정
경로 탐색에서 그래프, 시작점, 목적지는 공통 실행 데이터이며 휴리스틱은 A*에만 필요한 의존성이다. 다음은 구조 설명용 C# 의사 코드이며 실제 경로 탐색 구현은 포함하지 않는다.

```csharp
IStrategy<PathfindingInput, PathResult> strategy =
    new AStar(heuristic);
PathResult result = strategy.Execute(input);
strategy = new Dijkstra();
result = strategy.Execute(input);
```

A*와 Dijkstra 모두 동일한 최단 경로 계약을 만족하려면 음수가 아닌 간선 비용 등 전제 조건이 필요하다. A*의 최적성은 휴리스틱과 구현 조건에도 의존한다. BFS는 동일 비용 간선 등의 조건에서만 같은 최단 비용 계약을 만족한다.

## 5. 서로 다른 실행 입력
```csharp
IStrategy<MeleeInput, float> melee = new MeleeDamage();
IStrategy<AreaInput, float> area = new AreaDamage();
// melee = area; // 서로 다른 입력 계약이므로 컴파일 오류
```

공통 계약이 실제로 존재하지 않는다면 타입별 Context를 사용한다. 반드시 단일 실행 큐나 슬롯이 필요하다면 검증된 입력과 전략을 함께 묶은 Command 또는 명시적인 어댑터를 고려한다. object/dynamic과 강제 캐스팅으로 타입 검사를 우회하지 않는다.

## 6. 전략 조합 (Composition)
공격을 대상 탐색, 피해 계산, 효과 적용으로 나누면 물리/마법과 단일/광역의 조합을 독립적으로 변경할 수 있다.

```mermaid
flowchart LR
    A[AttackSystem] --> T[Targeting Strategy]
    A --> D[Damage Strategy]
    A --> E[Effect Strategy]
    T --> S[Single / Sphere / Cone]
    D --> M[Physical / Magic]
    E --> K[None / Burn / Stun]
```

| 공격 | 대상 탐색 | 피해 계산 | 효과 |
|---|---|---|---|
| 검 | Single | Physical | None |
| 회전 베기 | Sphere | Physical | Knockback |
| 파이어볼 | Sphere | Magic | Burn |
| 마법 화살 | Single | Magic | None |

각 단계는 자신의 계약을 정의하고 필요한 실행 데이터를 전달받는다. 단계별 분리는 조합이 실제로 필요한 경우에만 적용한다.

## 7. 선택 기준
| 방식 | 교체 범위 | 비용 및 한계 |
|---|---|---|
| 비제네릭 공통 인터페이스 | 동일 도메인 | 간결하지만 다른 도메인 재사용 제한 |
| Generic 공통 계약 | 동일 구체화 계약 | 타입 안전성, 범용 구조 |
| 전략별 입력 | 각 입력 계약 내부 | 다른 입력 타입 간 직접 교체 불가 |
| 생성자 설정/의존성 | 동일 실행 계약 | 실행마다 달라지는 데이터에는 부적합 |
| 전략 조합 | 단계별 계약 | 조합 및 설정 복잡도 증가 |

먼저 의미적 계약을 정의하고 공통 실행 입력을 추출한다. 설정과 의존성을 분리한 뒤에도 필수 실행 데이터가 다르다면 별도 입력 계약을 선택한다. Generic은 범용 라이브러리에 유용하지만 모든 도메인 인터페이스에 필수는 아니다.

## 실행 예제
[C# Input Design 예제](CSharp/Standard/InputDesign/README.md)는 고정 설정과 동적 입력의 차이 및 타입별 계약을 보여 준다. 기존 Example.Main에서 호출할 수 있는 독립적인 Run 메서드이며 실제 Unity 물리/전투 구현은 아니다.
