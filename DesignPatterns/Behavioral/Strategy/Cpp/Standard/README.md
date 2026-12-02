# C++ Standard
C++17: `g++ -std=c++17 Example.cpp -o example && ./example`. Runtime은 unique_ptr와 가상 함수, Policy는 템플릿, Functional은 std::function을 사용한다. Policy는 인라이닝 가능성이 있지만 성능을 보장하지 않는다. 이동된 Context는 재설정 전 실행하지 않는다.
