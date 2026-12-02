#pragma once
#include <functional>
#include <memory>
#include <map>
#include <stdexcept>
#include <utility>
template<class Key, class Base>
class RegistryFactory {
    using Creator = std::function<std::unique_ptr<Base>()>;
    std::map<Key, Creator> creators;
public:
    void Register(Key key, Creator creator) {
        // 중복 등록을 거부한다. 등록/조회 동시 실행은 지원하지 않는다.
        if (!creator || !creators.emplace(key, std::move(creator)).second)
            throw std::invalid_argument("Invalid or duplicate registration");
    }
    std::unique_ptr<Base> Create(Key key) const {
        auto result = creators.at(key)();
        if (!result) throw std::runtime_error("Creator returned null");
        return result;
    }
};
