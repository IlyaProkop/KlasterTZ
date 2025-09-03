### Архитектура (слои и роли)

- **Domain (ядро предметной области)**
  - Сущности: `Level` (содержит `Id`, `WordLength`, список `Word`, список `WordCluster`).
  - Value Objects (readonly struct): `LevelId`, `Word`, `WordCluster`, `WordLength` — инвариантность, сравнение по значению, валидации входных данных.
  - Контракты: `ILevelRepository`, `IProgressService`, `IGameLogicService`.
  - Адаптеры: `LevelDataAdapter` — сборка `Level` из ресурсных данных (приоритет ID берётся из имени ресурса).

- **Application (use-cases)**
  - `LevelManagementUseCase` — загрузка уровней, получение уровня по id/индексу, выбор следующего играбельного уровня.
  - `ProgressManagementUseCase` — сводка прогресса, следующий индекс для старта, доступ к списку завершённых уровней.
  - `GameplayUseCase` — проверка решения, фиксация завершения уровня, подсказки.

- **Infrastructure (внешние реализации)**
  - `ResourcesLevelRepository` — чтение уровней из `Resources/Levels` (Unity `TextAsset`), кэширование.
  - `ProgressService` + `IProgressStore` (`PlayerPrefsProgressStore`) — загрузка/сохранение прогресса в PlayerPrefs; хранит: список пройденных `LevelId`, `lastLevelIndex`, `lastSolvedOrder`.
  - `GameLogicService` — базовая логика валидации/подсчёта очков
  (сейчас валидация через заглушку `Level.IsValidSolution`)
  - `ResourcesProvider`, логирование, утилиты (пулы и т.п.).

- **Modules**
  - `Modules.Launcher` — экраны главного меню и победы (`MainMenuStart`, `VictoryStart`).
  - `Modules.WordClusters` — игровой модуль: `GamePresenter`, `GameView`, валидатор `GameplayValidator`.

- **Presentation (композиция/навигация)**
  - `BootstrapLifetimeScope` — корневой DI и регистрация модулей (VContainer).
  - `GameLifetimeScope`, `MainMenuLifetimeScope`, `VictoryLifetimeScope` — сцено‑специфичные регистрации.
  - `SceneNavigator` — загрузка сцен и передача параметров сцене (`LevelIndex`, `LevelId`).

### Хранилище уровней

- Папка: `Assets/Resources/Levels/` (JSON). Идентификатор уровня берётся из имени файла ресурса.
- `LevelDataAdapter.FromResourceData(data, resourceId)` формирует `Level`, где `LevelId = resourceId` (имя `TextAsset`).
- Репозиторий сортирует ID по `StringComparer.Ordinal`.

### Прогресс игрока

- Хранится в PlayerPrefs под ключом `Infrastructure.Constants.ResourcePaths.PROGRESS_KEY`.
- Основные операции:
  - `MarkLevelCompleted(LevelId id, int index)` — добавляет id в завершённые, обновляет `lastLevelIndex`.
  - `GetLastUnfinishedLevelIndex(IReadOnlyList<LevelId>)` — индекс первого незавершённого; возвращает -1, если все завершены.
  - `GetNextLevelIndex(int totalCount)` — циклический переход от `lastLevelIndex` (используется реже, для простого Next).
  - `ClearProgress()` — полный сброс прогресса.

### Игровой поток (game flow)

1) **Запуск приложения**
   - `BootstrapLifetimeScope` поднимает DI, регистрирует модули и навигацию (`ISceneNavigator`).
   - Загружается сцена главного меню.

2) **Главное меню (MainMenuStart)**
   - Получает список уровней через `LevelManagementUseCase.GetAllLevelsAsync()` и показывает прогресс.
   - Кнопка Play:
     - Запрашивает `ProgressManagementUseCase.GetNextPlayableLevelIndexAsync()`.
     - Если все уровни завершены, прогресс очищается и возвращается индекс 0.
     - Загружает сцену Game с параметром `LevelIndex`.

3) **Игра (GamePresenter в WordClusters)**
   - Старт: считывает `LevelIndex` из параметров сцены.
     - Если параметр не задан, берёт первый незавершённый через `IProgressService.GetLastUnfinishedLevelIndex` (или 0, если -1/все завершены).
   - Загружает `Level` и строит UI (`GameView`), размещает кластеры.
   - При изменении поля вызывает `GameplayValidator.Validate(...)`.
   - При успешном решении:
     - `IProgressService.MarkLevelCompleted(level.Id, levelIndex)`.
     - Сохраняет порядок слов, вычисляет счёт, открывает сцену Victory.

4) **Экран победы (VictoryStart)**

   - Кнопка Next Level:
     - Запрашивает `ProgressManagementUseCase.GetNextPlayableLevelIndexAsync()`.
     - Если все уровни завершены, прогресс очищается и возвращается 0.
     - Загружает сцену Game с `LevelIndex` следующего уровня.

### DI и зависимости

- Контейнер: VContainer.
- Регистрация сервисов/репозиториев выполняется в `Composition.Installers.BootstrapInstaller`.
- Модули регистрируются как `IModule`, `IGameModule`, `ILauncherModule` и резолвятся фабриками стартеров.

### Расширяемость архитектуры

- **Расширяемость системы загрузки уровней**
  - Для перехода на другой источник достаточно реализовать `NewLevelRepository : ILevelRepository` 

- **Расширяемость геймплея**
  - Для добавления режима достаточно подготовить уровни с `wordLength: 8` и соответствующие `clusters`  
  - Можно также под это поправить игровую логику через `IGameLogicService`

- **Заменяемость геймплея**
  - Геймплей инкапсулирован в модуль `Modules.WordClusters` и связан с остальной системой через интерфейсы (`ISceneNavigator`, `IProgressService`, `ILevelRepository`, `IGameLogicService`) и DTO (`LevelDto`).
  - Достаточно создать новый модуль `Modules.NewMode`, со своими `GamePresenter`/`GameView` и, при необходимости, своим валидатором (`IGameplayValidator`).
  - Модуль нужно будет зарегать в `BootstrapLifetimeScope.RegisterModules(...)` как `IGameModule`  

- **Уровни изоляции и точки расширения**
  - Данные: `ILevelRepository` (поставщик уровней), `LevelDataAdapter` (нормализация и сборка модели) — смена источника без каскадных правок.
  - Прогресс: `IProgressService` + `IProgressStore` (`PlayerPrefsProgressStore`) — легко заменить хранилище (например, облачное) на уровне DI.
  - Логика: `IGameLogicService` — настройка правил подсчёта очков/подсказок без изменения UI/данных.
  - Презентация/навигация: `ISceneNavigator`, модульность (`IGameModule`, `ILauncherModule`) — подключение и замена игровых режимов на уровне регистрации.

  ### Дополнительно

  - Использовались: VContainer и UniTask
  - Внимание UI и настройке проекта не уделялось
  
  
