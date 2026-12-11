# OOAD_Labs

Байбулов Ильяс — лабораторные по курсу «Объектно-ориентированный анализ и проектирование» (ПМиФИ ОмГТУ).
ЛР2: «Реализация движения объектов на игровом поле».

## Структура решения

- `SpaceBattle.slnx` — solution (.NET 11, `net11.0`).
- `SpaceBattle/` — игровой код.
- `SpaceBattle.Tests/` — тесты xUnit + Moq.
- `.github/workflows/ci.yml` — CI pipeline.

## Архитектура (кратко)

- `ICommand` — базовый контракт команд (ISP/OCP/DIP): единственный метод `Execute()`.
- Value-объекты:
  - `Vector` — n-мерный, целочисленный, неизменяемый; сложение покоординатное
    (размерности должны совпадать), равенство покоординатное (`Equals`/`==`/`!=`, `GetHashCode`).
  - `Angle` — рациональное число с общим знаменателем (`Denominator = 8`);
    числитель нормализуется по модулю знаменателя; сложение, равенство,
    неявное приведение к `double` в радианах для `Math.Sin`/`Math.Cos`.
- Команды (один тик игры):
  - `MoveCommand` — сдвиг позиции `IMovingObject` на вектор скорости;
  - `RotateCommand` — поворот `IRotatingObject` на угловую скорость;
  - `MacroCommand` — Composite: последовательное выполнение массива команд, без циклов;
  - `SendCommand` — передача команды в `ICommandReceiver`;
  - `CommandInjectableCommand` — обёртка с внедрением команды через `ICommandInjectable.Inject`
    (`Execute` без внедрения бросает `InvalidOperationException`).
- IoC: статический контейнер `Ioc` со скоупами (`BeginScope`/`EndScope`, стек словарей
    поверх корневого) и стратегиями разрешения `Func<object[], object>`;
    регистрации выполняются командами `RegisterIoCDependency*` (`Commands.Move`,
    `Commands.Rotate`, `Commands.Macro`, `Commands.Send`, `Actions.Start`, `Actions.Stop` и др.);
    макрокоманды собираются стратегией `ResolveMacroCommandStrategy` через `Specs.<операция>`
    (массив имён команд, каждая разрешается через IoC);
    изоляция тестов — `IoCTestBase` (свой скоуп на тест, `EndScope` в `Dispose`).
- Длительные операции:
  - `Actions.Start` (`StartCommand`) разрешает пер-тиковую команду `Commands.<операция>`,
    ставит её в очередь через `SendCommand` в `CommandQueueReceiver` (`HashSet<ICommand>`)
    и ведёт индекс `Queue.Index`: `(объект, операция) → команда`;
  - `Actions.Stop` (`StopCommand`) удаляет команду из очереди и индекса за O(1)
    (если операция не запущена — no-op).
    Начало/конец длительной операции — по трактовке длительности Дейкстры.
- Адаптеры игровых объектов разрешаются через `Ioc.Resolve("Adapters.*", obj)`
  (например, `Adapters.IMovingObject`); конструирование адаптеров — отдельная ЛР.

## CI

- Триггер только `pull_request` в `main`.
- Сборка один раз (`dotnet build -c Release`); тесты с `--no-build`.
- Гейт покрытия строк >= 90% (парсинг cobertura-отчёта).
- Отчёт покрытием комментарием в PR (ReportGenerator `MarkdownSummaryGithub` + sticky comment).

## Запуск

```bash
dotnet build
dotnet test
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage
```

## Процесс работы

Каждая задача — отдельный issue (с assignee) → ветка на GitHub из issue → PR с `Closes #N` → merge → удаление ветки.
