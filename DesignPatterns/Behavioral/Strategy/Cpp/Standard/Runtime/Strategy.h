#pragma once
#include <memory>
#include <stdexcept>
#include <utility>
template<class Input, class Result>
struct IStrategy {
    virtual ~IStrategy() = default;
    virtual Result Execute(const Input&) const = 0;
};
template<class Input, class Result, class Algorithm>
class StrategyAdapter final : public IStrategy<Input, Result> {
    Algorithm algorithm;
public:
    explicit StrategyAdapter(Algorithm value = {}) : algorithm(std::move(value)) {}
    Result Execute(const Input& input) const override { return algorithm(input); }
};
template<class Input, class Result>
class StrategyContext {
    using Strategy = IStrategy<Input, Result>;
    std::unique_ptr<Strategy> strategy;
public:
    explicit StrategyContext(std::unique_ptr<Strategy> value) { SetStrategy(std::move(value)); }
    void SetStrategy(std::unique_ptr<Strategy> value) {
        // 단독 소유권을 유지하며 런타임에 구현을 교체한다.
        if (!value) throw std::invalid_argument("Null strategy");
        strategy = std::move(value);
    }
    Result Execute(const Input& input) const { return strategy->Execute(input); }
};
