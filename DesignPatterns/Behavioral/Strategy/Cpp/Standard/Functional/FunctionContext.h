#pragma once
#include <functional>
#include <stdexcept>
#include <utility>
template<class Input, class Result>
class FunctionContext {
    std::function<Result(const Input&)> strategy;
public:
    explicit FunctionContext(std::function<Result(const Input&)> value) { SetStrategy(std::move(value)); }
    void SetStrategy(std::function<Result(const Input&)> value) {
        // 타입 소거로 서로 다른 함수 객체를 동일한 계약으로 저장한다.
        if (!value) throw std::invalid_argument("Empty strategy");
        strategy = std::move(value);
    }
    Result Execute(const Input& input) const { return strategy(input); }
};
