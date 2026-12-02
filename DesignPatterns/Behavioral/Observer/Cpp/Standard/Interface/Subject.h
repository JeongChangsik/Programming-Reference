#pragma once
#include <memory>
#include <vector>
#include <algorithm>
template<class T>
struct IObserver {
    virtual ~IObserver() = default;
    virtual void OnNotify(const T& value) = 0;
};
template<class T>
class Subject {
    std::vector<std::weak_ptr<IObserver<T>>> observers;
public:
    void Subscribe(const std::shared_ptr<IObserver<T>>& observer) {
        if (!observer) return;
        for (auto& item : observers)
            if (item.lock() == observer) return;
        observers.push_back(observer);
    }
    void Unsubscribe(const std::shared_ptr<IObserver<T>>& observer) {
        observers.erase(std::remove_if(observers.begin(), observers.end(),
            [&](auto& item) { auto ptr = item.lock(); return !ptr || ptr == observer; }), observers.end());
    }
    void Publish(const T& value) {
        // weak_ptr는 구독 때문에 관찰자의 수명이 연장되는 것을 방지한다.
        observers.erase(std::remove_if(observers.begin(), observers.end(),
            [](auto& item) { return item.expired(); }), observers.end());
        // 콜백 내부의 구독 변경이 현재 순회를 무효화하지 않도록 복사한다.
        auto snapshot = observers;
        for (auto& item : snapshot)
            if (auto observer = item.lock()) observer->OnNotify(value);
    }
};
