# C++ Standard
C++17: `g++ -std=c++17 Example.cpp -o example && ./example`. Interface는 weak_ptr, Callback은 RAII 구독 토큰을 사용한다. 토큰을 보관해야 구독이 유지된다. 콜백의 참조 캡처 수명은 호출자가 보장한다. 스냅샷에서 함수 객체를 복사하므로 가변 람다 내부 상태의 지속성은 보장하지 않는다. 공유 상태가 필요하면 명시적으로 외부 상태를 관리한다.
