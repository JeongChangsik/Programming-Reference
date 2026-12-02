#pragma once
#include <utility>
template<class Policy>
class PolicyContext {
    Policy policy;
public:
    explicit PolicyContext(Policy value = {}) : policy(std::move(value)) {}
    // 타입이 컴파일 시 결정되므로 가상 호출 없이 실행할 수 있다.
    // 다른 정책 타입으로 바꾸려면 다른 Context 타입이 필요하다.
    template<class Input>
    auto Execute(const Input& input) const { return policy(input); }
};
