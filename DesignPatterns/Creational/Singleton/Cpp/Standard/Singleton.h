#pragma once
template<class T>
class Singleton {
public:
    static T& GetInstance() {
        // C++11 이상: 함수 지역 static 초기화는 동시 접근에도 한 번만 수행된다.
        // 내부 상태의 동시 읽기/쓰기는 별도 동기화가 필요하다.
        static T instance;
        return instance;
    }
    // 복사와 이동을 통한 추가 객체 생성 방지.
    Singleton(const Singleton&) = delete;
    Singleton& operator=(const Singleton&) = delete;
    Singleton(Singleton&&) = delete;
    Singleton& operator=(Singleton&&) = delete;
protected:
    Singleton() = default;
    ~Singleton() = default;
};
