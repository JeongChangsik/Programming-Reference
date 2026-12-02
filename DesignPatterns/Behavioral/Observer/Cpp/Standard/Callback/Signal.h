#pragma once
#include <functional>
#include <map>
#include <memory>
#include <utility>
#include <stdexcept>
#include <cstddef>
template<class T>
class Signal {
    using Callback = std::function<void(const T&)>;
    struct State { std::size_t next = 0; std::map<std::size_t, Callback> callbacks; };
    std::shared_ptr<State> state = std::make_shared<State>();
public:
    Signal() = default;
    Signal(const Signal&) = delete;
    Signal& operator=(const Signal&) = delete;
    class Subscription {
        std::weak_ptr<State> state;
        std::size_t id;
    public:
        Subscription(std::weak_ptr<State> s, std::size_t i) : state(std::move(s)), id(i) {}
        Subscription(const Subscription&) = delete;
        Subscription& operator=(const Subscription&) = delete;
        Subscription(Subscription&& other) noexcept : state(std::move(other.state)), id(other.id) {}
        ~Subscription() { Reset(); }
        void Reset() {
            // 발행자가 먼저 소멸해도 안전하게 구독을 해제한다.
            if (auto s = state.lock()) s->callbacks.erase(id);
            state.reset();
        }
    };
    Subscription Subscribe(Callback callback) {
        if (!callback) throw std::invalid_argument("Empty callback");
        auto id = state->next++;
        state->callbacks.emplace(id, std::move(callback));
        return Subscription(state, id);
    }
    void Publish(const T& value) {
        auto snapshot = state->callbacks;
        for (auto& item : snapshot) item.second(value);
    }
};
