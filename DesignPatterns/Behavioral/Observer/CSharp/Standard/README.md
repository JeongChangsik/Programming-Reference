# C# Standard
.NET 8: `dotnet run`. Interface 구독은 IDisposable 토큰으로 해제하며 중복 구독은 각각 독립적이다. event 방식은 += / -= 를 사용하며 동일 delegate를 보관해야 해제할 수 있다. 발행 권한을 제한하려면 Signal 인스턴스를 발행자 내부에 보관하거나 도메인 객체의 event만 노출한다. 이 예제의 IObserver는 BCL IObserver와 별개인 단순 알림 계약이다.
