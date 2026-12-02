#include "Interface/Subject.h"
#include "Callback/Signal.h"
#include <cassert>
struct HealthChanged { int previous; int current; };
struct HealthUI final : IObserver<HealthChanged> {
    int current = 100;
    void OnNotify(const HealthChanged& value) override { current = value.current; }
};
int main() {
    Subject<HealthChanged> subject;
    auto ui = std::make_shared<HealthUI>();
    subject.Subscribe(ui);
    subject.Publish({100, 80});
    assert(ui->current == 80);
    subject.Unsubscribe(ui);
    subject.Publish({80, 60});
    assert(ui->current == 80);
    Signal<HealthChanged> signal;
    int count = 0;
    { auto token = signal.Subscribe([&](const HealthChanged&) { ++count; });
      signal.Publish({100, 80}); }
    signal.Publish({80, 60});
    assert(count == 1);
}
