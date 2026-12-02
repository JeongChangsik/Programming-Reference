#include "Singleton.h"
#include <cassert>
#include <iostream>
// CRTP: 파생 타입을 부모 템플릿에 전달한다.
class GameManager final : public Singleton<GameManager> {
    friend class Singleton<GameManager>;
    // friend만 private 생성자와 소멸자에 접근 가능하다.
    GameManager() = default;
    ~GameManager() = default;
public:
    void StartGame() { std::cout << "Game Start\n"; }
};
int main() {
    auto& a = GameManager::GetInstance();
    auto& b = GameManager::GetInstance();
    assert(&a == &b);
    a.StartGame();
}
