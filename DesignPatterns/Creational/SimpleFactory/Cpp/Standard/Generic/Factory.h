#pragma once
#include <memory>
#include <type_traits>
#include <utility>
template<class Base>
struct Factory {
    template<class T, class... Args>
    static std::unique_ptr<Base> Create(Args&&... args) {
        // 컴파일 시 상속 관계를 검사한다. 완벽 전달로 생성자 인자를 보존한다.
        static_assert(std::is_convertible_v<T*, Base*>);
        static_assert(std::has_virtual_destructor_v<Base>);
        return std::make_unique<T>(std::forward<Args>(args)...);
    }
};
