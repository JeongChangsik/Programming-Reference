# Meyers Singleton
C++11 이상. 예제: `g++ -std=c++17 Example.cpp -o example && ./example`.
파생 클래스는 private 생성자와 friend를 선언한다. 정적 객체 소멸 순서 및 종료 이후 접근에 주의한다.
근거: https://en.cppreference.com/w/cpp/language/storage_duration
