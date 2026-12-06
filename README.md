# CrossApp

Наскрізний проєкт з крос-платформного програмування.

## Предметна область

**Склад**

### Сутності

* `Product` — товар;
* `StockBatch` — партія товару;
* `Warehouse` — склад;
* `Movement` — рух товару.

### Призначення

Програма призначена для обліку залишків товарів по партіях та контролю їх руху між складами.

## Технології

* .NET 8
* C#
* Console Application
* Git
* GitHub

## Структура проєкту

```text
CrossApp/
├── .git/
├── .gitignore
├── CrossApp.sln
├── README.md
└── src/
    └── Cli/
        ├── Cli.csproj
        └── Program.cs
```

## Перевірка середовища

Використано:

* OS: Windows 11
* Architecture: x64
* .NET SDK: 8.0.403
* .NET Runtime: 8.0.10
* Git: 2.51.0.windows.1

## Запуск

Для запуску консольного застосунку:

```powershell
dotnet run --project src/Cli
```

Програма виводить інформацію про:

* операційну систему;
* середовище виконання;
* архітектуру процесу;
* версію .NET;
* каталог застосунку;
* поточний каталог;
* предметну область;
* сутності проєкту.

## Додаткове завдання 1 — Self-contained публікація

Виконано публікацію застосунку без залежності від попередньо встановленого .NET Runtime.

### Windows x64

```powershell
dotnet publish src/Cli -c Release -r win-x64 --self-contained true
```

Розмір каталогу публікації:

**70,65 MB**

### Linux x64

```powershell
dotnet publish src/Cli -c Release -r linux-x64 --self-contained true
```

Розмір каталогу публікації:

**70,57 MB**

### Порівняння

| Runtime Identifier |   Розмір |
| ------------------ | -------: |
| `win-x64`          | 70,65 MB |
| `linux-x64`        | 70,57 MB |

Різниця становить приблизно **0,08 MB**, тому розміри self-contained публікацій для Windows і Linux є практично однаковими.

## Додаткове завдання 2 — JSON-режим

До консольного застосунку додано підтримку аргументу `--json`.

Звичайний запуск:

```powershell
dotnet run --project src/Cli
```

Запуск у JSON-режимі:

```powershell
dotnet run --project src/Cli -- --json
```

У JSON-режимі вся інформація виводиться одним рядком у форматі JSON за допомогою `System.Text.Json`.

Приклад:

```json
{
  "Application": "CrossApp",
  "Student": "Дмитрієв Гліб Олександрович",
  "Group": "ФЕІ-36",
  "ProcessArchitecture": "X64",
  "DotNetVersion": "8.0.10",
  "Runtime": ".NET 8.0.10",
  "Domain": "Склад",
  "Entities": [
    "Product",
    "StockBatch",
    "Warehouse",
    "Movement"
  ]
}
```

## Git

Проєкт зберігається у Git-репозиторії.

Основна гілка:

```text
main
```

Репозиторій GitHub:

`https://github.com/dmytriievhlib/CrossApp.git`

Перший коміт:

```text
lab01: solution CrossApp, Cli, вибір домену
```

Другий коміт:

```text
lab01: self-contained publish and JSON output
```

## Результат

У межах лабораторної роботи створено початковий каркас крос-платформного проєкту `CrossApp`, налаштовано середовище .NET 8, Git-репозиторій та консольний застосунок. Перевірено компіляцію і запуск програми, виконано self-contained публікацію для Windows та Linux, а також реалізовано додатковий JSON-режим.

## Лабораторна робота 2

### Структура проєкту

```text
CrossApp/
├── CrossApp.sln
├── README.md
├── .gitignore
└── src/
    ├── Core/
    │   ├── Core.csproj
    │   └── EnvironmentInfo.cs
    └── Cli/
        ├── Cli.csproj
        └── Program.cs
```

### Архітектура

Проєкт складається з двох частин:

* `Core` — бібліотека класів, що містить спільну логіку отримання інформації про середовище виконання.
* `Cli` — консольний застосунок, який використовує бібліотеку `Core`.

Залежність між проєктами одностороння:

```text
Cli → Core
```

`Core` не залежить від `Cli`.

### Multi-targeting

Обидва проєкти налаштовані для компіляції під:

* `net8.0`
* `net10.0`

Збірка обох TFM виконана успішно.

Для демонстрації умовної компіляції використано:

```csharp
#if NET10_0_OR_GREATER
private const string BuildNote = "збірка під net10.0";
#else
private const string BuildNote = "збірка під net8.0";
#endif
```

Перевірка:

```text
net8.0  → збірка під net8.0
net10.0 → збірка під net10.0
```

### Публікація

| Режим                         |           Результат |
| ----------------------------- | ------------------: |
| Framework-dependent `win-x64` |            0,168 МБ |
| Self-contained `win-x64`      |            70,66 МБ |
| Self-contained + SingleFile   |   64,40 МБ, 3 файли |
| Self-contained + Trimmed      | 18,12 МБ, 28 файлів |
| Self-contained `linux-x64`    |            70,53 МБ |

Framework-dependent публікація має значно менший розмір, оскільки .NET Runtime не включається до публікації. Для її запуску на цільовій системі потрібен відповідний встановлений runtime.

Self-contained публікація містить необхідний .NET Runtime, тому має значно більший розмір, але не потребує окремого встановлення .NET Runtime.

### Single-file

Для публікації SingleFile використано параметр:

```text
-p:PublishSingleFile=true
```

Отримано 3 файли загальним розміром 64,40 МБ. Основним виконуваним файлом є `Cli.exe`.

Публікація успішно запускається у Windows.

### Trimming

Для оптимізації розміру використано:

```text
-p:PublishTrimmed=true
```

Отримано 28 файлів загальним розміром 18,12 МБ.

Застосунок після trimming успішно запускається. Під час збірки попереджень та помилок не виникло.

Trimming може створювати проблеми для застосунків, які активно використовують reflection або інший динамічний виклик коду, оскільки тример може видалити код, який не був виявлений як необхідний.

### Linux-публікація

Застосунок було опубліковано для:

```text
linux-x64
```

у режимі self-contained.

Розмір публікації — 70,53 МБ.

Linux-збірку було запущено в Docker-контейнері:

```text
mcr.microsoft.com/dotnet/runtime-deps:10.0
```

Результат запуску:

```text
ОС                  : Ubuntu 24.04.4 LTS
Runtime              : .NET 8.0.31
Архітектура          : X64
RID (визначено)      : linux-x64
RID (від .NET)       : linux-x64
Каталог              : /app/
Примітка збірки      : збірка під net8.0
```

Таким чином, Linux-публікація, створена у Windows, успішно працює в Linux-середовищі Docker.

### Висновок

У лабораторній роботі створено бібліотеку `Core` та консольний застосунок `Cli`, налаштовано залежність `Cli → Core` і multi-targeting для `net8.0` та `net10.0`. Досліджено framework-dependent, self-contained, SingleFile та trimmed режими публікації. Також виконано крос-платформну публікацію `linux-x64` та підтверджено її роботу в Docker-контейнері.

## Лабораторна робота 3 — records, pattern matching та імпорт даних

### Тема

Базові типи домену: `records`, pattern matching, імпорт CSV/JSON.

### Реалізовано

У лабораторній роботі реалізовано:

* `ProductDto` як `record`;
* `WarehouseDto` як `record`;
* універсальний `ImportResult<T>`;
* імпорт товарів із CSV;
* імпорт товарів із JSON;
* обробку помилкових CSV-рядків без зупинки всього імпорту;
* pattern matching через `switch` expression;
* розпізнавання різнорідних записів за префіксом `P` та `W`;
* вибір імпортера за розширенням файлу;
* статистику імпорту.

### Структура Lab 3

```text
data/
├── sample.csv
├── sample.json
└── mixed.csv

src/
├── Core/
│   ├── Dto/
│   │   ├── ProductDto.cs
│   │   ├── WarehouseDto.cs
│   │   └── ImportResult.cs
│   └── Import/
│       ├── ProductCsvImporter.cs
│       ├── ProductJsonImporter.cs
│       └── MixedCatalogImporter.cs
└── Cli/
    └── Program.cs
```

### CSV-імпорт

Файл `data/sample.csv` містить 10 коректних записів і 3 навмисно пошкоджені записи.

Пошкоджені рядки:

* рядок 12 — недостатня кількість колонок;
* рядок 13 — некоректне значення кількості;
* рядок 14 — порожній SKU.

Результат:

```text
Завантажено записів: 10
Статистика: усього 13 | прийнято 10 | пропущено 3 | помилок 23,1%
```

### JSON-імпорт

Для файлу `data/sample.json` використовується `System.Text.Json`.

Імпортер підтримує нечутливість до регістру назв властивостей через:

```csharp
var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};
```

Результат тестування:

```text
Завантажено записів: 5
Статистика: усього 5 | прийнято 5 | пропущено 0 | помилок 0,0%
```

### Різнорідні записи

Файл `data/mixed.csv` містить два типи записів:

```text
P;... — ProductDto
W;... — WarehouseDto
```

Розпізнавання виконується через pattern matching та `switch`.

Результат тестування:

```text
ТОВАР  P-201 ...
ТОВАР  P-202 ...
ТОВАР  P-203 ...
СКЛАД  W-001 ...
СКЛАД  W-002 ...
ТОВАР  P-204 ...
СКЛАД  W-003 ...
ТОВАР  P-205 ...

Статистика: усього 8 | прийнято 8 | пропущено 0 | помилок 0,0%
```

### Вибір імпортера

CLI визначає формат за розширенням:

```text
.csv  → CSV importer
.json → JSON importer
```

Для непідтримуваного розширення виводиться повідомлення:

```text
Непідтримуване розширення файлу: .txt
Підтримуються: .csv та .json
```

### Ключові можливості C#

У роботі використано:

* `record`;
* nullable reference type `string?`;
* `switch` expression;
* property/list/type patterns;
* `when`;
* `System.Text.Json`;
* `CultureInfo`/локалізаційно незалежний підхід до числових даних;
* `IReadOnlyList<T>`;
* generic `ImportResult<T>`.

# Лабораторна робота №4 — Доменна модель: сутності, інваріанти, інкапсуляція

## Мета

Створити доменну модель для предметної області «Склад» з чітко визначеними правилами коректності. Забезпечити неможливість створення або переведення сутності у некоректний стан за допомогою інкапсуляції, фабричних методів, інваріантів та винятків.

## Тема

**Доменна модель: сутності, інваріанти, інкапсуляція.**

## Структура

Основна доменна сутність:

```text
src/
├── Core/
│   ├── Dto/
│   │   ├── ProductDto.cs
│   │   ├── ImportResult.cs
│   │   └── EntityImportResult.cs
│   ├── Domain/
│   │   ├── Product.cs
│   │   ├── Reader.cs
│   │   ├── BookCopy.cs
│   │   ├── LibraryService.cs
│   │   ├── Order.cs
│   │   └── OrderStatus.cs
│   └── Import/
│       ├── ProductCsvImporter.cs
│       └── ProductEntityImporter.cs
└── Cli/
    └── Program.cs
```

## Основна сутність Product

Сутність `Product` описує товар на складі.

Властивості:

* `Id` — ідентифікатор товару;
* `Sku` — артикул;
* `Name` — назва;
* `Unit` — одиниця вимірювання;
* `Quantity` — поточний залишок.

Для зміни кількості використовуються методи:

```text
RegisterArrival(int amount)
Issue(int amount)
```

Безпосередня зміна `_quantity` ззовні заборонена.

## Інваріанти Product

| Правило                                         | Перевірка           |
| ----------------------------------------------- | ------------------- |
| Ідентифікатор не може бути порожнім             | `Product.Create()`  |
| SKU не може бути порожнім                       | `Product.Create()`  |
| Назва не може бути порожньою                    | `Product.Create()`  |
| Початковий залишок не може бути від'ємним       | `Product.Create()`  |
| Кількість приходу має бути більшою за 0         | `RegisterArrival()` |
| Кількість видачі має бути більшою за 0          | `Issue()`           |
| Не можна видати більше товару, ніж є на залишку | `Issue()`           |

Для порушень використовуються:

* `ArgumentException`;
* `ArgumentOutOfRangeException`;
* `InvalidOperationException`.

## DTO та сутність

`ProductDto` використовується для передачі та збереження даних.

`Product` є доменною сутністю та відповідає за бізнес-правила і коректність свого стану.

Перетворення між ними:

```text
Product.ToDto()
Product.FromDto(ProductDto)
```

Таким чином, DTO не містить доменної логіки, а сутність захищає свої інваріанти.

## Додаткове завдання 1

Реалізовано перетворення результату імпорту `ImportResult<ProductDto>` у доменні сутності `Product`.

Коректні DTO перетворюються на сутності, а помилки імпорту та помилки порушення інваріантів зберігаються у списку помилок.

Результат перевірки:

```text
Створено сутностей: 2
Помилок: 1
 - рядок 15: кількість не є числом
```

## Додаткове завдання 2

Реалізовано правило між двома сутностями:

* `Reader` — читач;
* `BookCopy` — примірник книги;
* `LibraryService` — сервіс, який контролює правило видачі.

Максимальна кількість відкритих видач для одного читача — 5.

Спроба виконати шосту видачу завершується:

```text
InvalidOperationException
```

із поясненням причини порушення правила.

## Додаткове завдання 3

Реалізовано явний стан замовлення:

```text
Draft
Confirmed
Cancelled
```

Для перевірки переходів використовується `switch` expression.

Дозволені переходи реалізовані у коді доменної моделі. Недозволений перехід викликає `InvalidOperationException`.

Перевірено перехід:

```text
Draft → Confirmed
```

та спробу:

```text
Confirmed → Cancelled
```

яка була відхилена доменною моделлю.

## Перевірка

Основний сценарій:

```text
P-001 [SKU-001] Цемент М400 25кг — 100 шт
P-001 [SKU-001] Цемент М400 25кг — 120 шт
```

Після перевірки `ToDto()` / `FromDto()`:

```text
DTO: P-001 | SKU-001 | Цемент М400 25кг | 120 шт
Відновлена сутність: P-001 [SKU-001] Цемент М400 25кг — 120 шт
Результат: True
```

Перевірка порушень:

```text
видача більша за залишок: InvalidOperationException
порожній SKU: ArgumentException
від'ємний залишок: ArgumentOutOfRangeException
```

Після невдалих операцій стан товару залишився коректним:

```text
Стан після відмов: P-001 [SKU-001] Цемент М400 25кг — 120 шт
```

## Запуск

З кореня репозиторію:

```powershell
dotnet restore
dotnet build
dotnet run --project src\Cli
```

## Git

Лабораторна робота №4 збережена в окремих комітах:

```text
lab04: domain entity and invariants
lab04: add optional domain tasks
```

Поточна гілка:

```text
main
```

Репозиторій:

```text
https://github.com/dmytriievhlib/CrossApp.git
```

## Результат

У лабораторній роботі реалізовано доменну сутність `Product`, інкапсуляцію її стану, фабричне створення, перевірку інваріантів, методи зміни стану та перетворення DTO ↔ Entity.

Також виконано додаткові завдання з імпорту DTO у сутності, міжсутнісного правила та керування станами замовлення.

# Лабораторна робота №5

## Тема

**Сервісний шар: інтерфейси, два сховища, ручний DI**

## Мета

Реалізувати сервісний шар, незалежний від конкретного способу зберігання даних, використовуючи інтерфейс `ICatalogStore`, дві взаємозамінні реалізації сховища та ручне впровадження залежностей без використання DI-контейнера.

## Предметна область

Предметна область проєкту — **складський облік товарів**.

Головна доменна сутність — `Product`.

Основні операції з товарами:

* додавання товару;
* отримання списку товарів;
* пошук за ID;
* зміна кількості при надходженні;
* зміна кількості при видачі;
* видалення товару;
* пошук за заданою умовою.

## Структура

```text
src/
├── Core/
│   ├── Abstractions/
│   │   └── ICatalogStore.cs
│   ├── Domain/
│   │   └── Product.cs
│   ├── Dto/
│   │   └── ProductDto.cs
│   ├── Services/
│   │   └── CatalogService.cs
│   ├── Storage/
│   │   ├── InMemoryCatalogStore.cs
│   │   ├── FileCatalogStore.cs
│   │   ├── CachingCatalogStore.cs
│   │   └── StoreFactory.cs
│   └── SampleData.cs
│
└── Cli/
    └── Program.cs

data/
└── catalog.json
```

## Інтерфейс ICatalogStore

Інтерфейс визначає спільний контракт для роботи зі сховищем:

```csharp
public interface ICatalogStore
{
    IReadOnlyList<Product> List();
    Product? GetById(string id);
    void Add(Product item);
    void Update(Product item);
    bool Remove(string id);
}
```

`CatalogService` працює тільки з `ICatalogStore`, тому не залежить від конкретної реалізації сховища.

## Реалізації сховищ

### InMemoryCatalogStore

Зберігає товари в оперативній пам'яті за допомогою `Dictionary<string, Product>`.

Для запуску використовується:

```powershell
dotnet run --project src/Cli
```

Початкові дані завантажуються з `SampleData.Products()`.

### FileCatalogStore

Зберігає товари у JSON-файлі.

Для запуску використовується:

```powershell
dotnet run --project src/Cli -- --file
```

Файл створюється у каталозі:

```text
data/catalog.json
```

Фактичний шлях під час запуску з `net8.0`:

```text
src/Cli/bin/Debug/net8.0/data/catalog.json
```

Дані зберігаються між запусками програми.

## Сервісний шар

`CatalogService` отримує `ICatalogStore` через конструктор:

```csharp
public CatalogService(ICatalogStore store)
{
    _store = store
        ?? throw new ArgumentNullException(nameof(store));
}
```

Сервіс реалізує основні операції над товарами та не створює конкретне сховище самостійно.

Схема залежностей:

```text
Cli
 ↓
CatalogService
 ↓
ICatalogStore
 ↙           ↘
InMemory    File
```

## Composition Root

Створення конкретних залежностей виконується в `Program.cs` через `StoreFactory`:

```csharp
ICatalogStore store = StoreFactory.Create(args);

ICatalogStore cachedStore =
    new CachingCatalogStore(store);

var service = new CatalogService(cachedStore);
```

Таким чином, `Program.cs` є точкою складання залежностей.

## Додаткові завдання

### 1. CachingCatalogStore

Додано декоратор `CachingCatalogStore`, який працює поверх будь-якого `ICatalogStore`.

Він кешує результати `GetById()` та очищає відповідний запис кешу після `Add()`, `Update()` або `Remove()`.

Схема:

```text
CatalogService
      ↓
CachingCatalogStore
      ↓
ICatalogStore
   ↙       ↘
Memory    File
```

### 2. Пошук через Func<Product, bool>

До `CatalogService` додано метод:

```csharp
public IReadOnlyList<Product> Search(
    Func<Product, bool> predicate)
{
    ArgumentNullException.ThrowIfNull(predicate);

    return _store
        .List()
        .Where(predicate)
        .ToList();
}
```

Приклад використання:

```csharp
var searchResults = service.Search(
    product => product.Quantity >= 100);
```

У режимі `InMemoryCatalogStore` за цією умовою було знайдено **11 товарів**.

### 3. StoreFactory

Створено `StoreFactory`, який визначає сховище за аргументами командного рядка.

Без параметра:

```text
InMemoryCatalogStore
```

З параметром:

```text
--file
```

використовується:

```text
FileCatalogStore
```

## Перевірка роботи

При звичайному запуску:

```text
=== CrossApp — лабораторна робота №5 ===
Основне сховище: InMemoryCatalogStore
Декоратор: CachingCatalogStore
```

При запуску з `--file`:

```text
=== CrossApp — лабораторна робота №5 ===
Основне сховище: FileCatalogStore
Декоратор: CachingCatalogStore
```

Перевірено:

* виведення списку товарів;
* додавання товару;
* надходження товару;
* видачу товару;
* пошук за ID;
* пошук за умовою `Func<Product, bool>`;
* обробку помилки для неіснуючого ID;
* видалення товару;
* роботу файлового сховища;
* збереження даних у JSON.

## Технології

* C#
* .NET 8
* .NET 10
* Git
* GitHub
* JSON
* `ICatalogStore`
* ручний Dependency Injection
* Factory
* Decorator
* `Func<Product, bool>`

## Git

Основний коміт лабораторної:

```text
2f635db lab05: service layer and interchangeable stores
```

Додаткові завдання:

```text
8bc7587 lab05: add optional decorator search and factory
```

Репозиторій:

```text
https://github.com/dmytriievhlib/CrossApp
```
## Лабораторна робота № 6 — Доменні події, Action/Func та лямбди

### Мета роботи

Реалізувати механізм доменних подій для повідомлення про зміни каталогу товарів, навчитися працювати з делегатами `Action` і `Func`, лямбда-виразами, підпискою та відпискою від подій.

### Структура проєкту

У межах лабораторної роботи додано та змінено такі компоненти:

```text
src/
├── Core/
│   ├── Abstractions/
│   │   └── INotificationSink.cs
│   ├── Events/
│   │   ├── CatalogChangeKind.cs
│   │   └── CatalogChangedEventArgs.cs
│   ├── Import/
│   │   └── ProductCsvImporter.cs
│   ├── Notifications/
│   │   ├── ConsoleSink.cs
│   │   └── FileSink.cs
│   └── Services/
│       └── CatalogService.cs
└── Cli/
    ├── Program.cs
    └── Cli.csproj

data/
└── sample.csv
```

### Архітектура та реалізація

**Доменні події.** У `CatalogService` реалізовано подію `Changed`, яка сповіщає підписників про додавання товару, надходження, видачу та видалення. Для передавання даних використовується `CatalogChangedEventArgs`.

**Делегати та лямбда-вирази.** Для пошуку товарів застосовується `Func<Product, bool>`. Для передавання повідомлень про пропущені рядки CSV використовується `Action<string>`.

**Підписка та відписка.** У `Program.cs` реалізовано підписку на подію через `+=` і відписку через `-=`. Після відписки конкретний обробник перестає отримувати повідомлення.

**Сповіщення та журналювання.** Реалізовано інтерфейс `INotificationSink` і класи `ConsoleSink` та `FileSink`. Повідомлення про зміни виводяться в консоль і записуються у файл `logs/app.log`.

**Обробка CSV.** Імпортер повідомляє про некоректні рядки через переданий `Action<string>`, а підсумок імпорту містить список успішно оброблених записів і помилок.

### Команди перевірки

Збірка рішення:

```powershell
dotnet build
```

Запуск для .NET 8:

```powershell
dotnet run --project src\Cli\Cli.csproj --framework net8.0
```

### Результати тестування

| Перевірка | Результат |
|---|---|
| Збірка для .NET 8 | Успішна |
| Збірка для .NET 10 | Успішна |
| Додавання та надходження товару | Працює |
| Підписка та відписка від події | Перевірено |
| Журналювання змін | Працює |
| Імпорт CSV | 10 товарів |
| Некоректні рядки CSV | 4 помилки |

Під час збірки виникало попередження `NU1900` через недоступність сервера NuGet для отримання даних про вразливості пакетів. Воно не завадило успішній збірці.

### Додаткові завдання

1. Реалізовано `INotificationSink`, `ConsoleSink` і `FileSink` для порівняння подій зі сповіщеннями через інтерфейс.
2. Додано параметр `Action<string>` до `ProductCsvImporter.Load` для повідомлення про пропущені рядки.
3. Розглянуто особливості `async void` в обробниках подій та переваги використання `async Task` для звичайних асинхронних методів.

### Висновок

У результаті виконання лабораторної роботи реалізовано доменні події, механізм підписки та відписки, пошук за допомогою `Func`, передавання повідомлень через `Action<string>` і журналювання змін каталогу. Перевірено роботу програми для .NET 8 і .NET 10. Імпорт CSV успішно обробив 10 товарів і виявив 4 помилкові рядки.

# Лабораторна робота № 7 — Звіти через LINQ: фільтри, проєкції, групування, топ-N, агрегати

## Мета роботи

Навчитися використовувати LINQ для фільтрації, проєкції, сортування, групування та агрегування даних. Реалізувати звіти для предметної області «Склад», дослідити відкладене виконання запитів і порівняти продуктивність обробки колекцій.

## Тема

Звіти через LINQ: фільтри, проєкції, групування, топ-N, агрегати.

## Структура проєкту

У межах лабораторної роботи додано компоненти для формування звітів:

src/
├── Core/
│   ├── Reports/
│   │   ├── StockLine.cs
│   │   ├── GroupSummary.cs
│   │   ├── ReportService.cs
│   │   ├── EnumerableReportExtensions.cs
│   │   ├── StockMovement.cs
│   │   ├── ProductMovementSummary.cs
│   │   ├── AdditionalReportService.cs
│   │   └── ReportBenchmark.cs
│   └── SampleData.cs
└── Cli/
    └── Program.cs

## Реалізація звітів

### Фільтрація та проєкція

Для формування звіту про товари з низьким залишком використовується LINQ:

- `Where()` — відбирає товари за умовою;
- `OrderBy()` — сортує за кількістю;
- `ThenBy()` — додатково сортує за SKU;
- `Select()` — перетворює доменні об'єкти на `StockLine`;
- `ToList()` — матеріалізує результат у список.

Для звіту про низькі залишки використовується поріг 10 одиниць.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-low

Результат містить товари з такими залишками:

| SKU | Назва | Кількість |
|---|---|---:|
| SKU-020 | Щітка малярна | 2 |
| SKU-019 | Рукавиці робочі | 5 |
| SKU-021 | Стрічка монтажна | 8 |

### Звіт ТОП-N

Метод `TopByQuantity()` формує рейтинг товарів за кількістю залишку. Використовуються сортування за спаданням, додаткове сортування за SKU та вибір перших N елементів.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-top

Звіт виводить п'ять товарів із найбільшими залишками.

### Групування та агрегування

Метод `ByUnit()` групує товари за одиницями вимірювання за допомогою `GroupBy()`.

Для кожної групи обчислюються:

- кількість товарів через `Count()`;
- сумарний залишок через `Sum()`;
- сортування груп за сумарним залишком.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-groups

Приклад результату:

| Одиниця | Кількість товарів | Загальний залишок |
|---|---:|---:|
| шт | 8 | 4693 |
| м | 3 | 1258 |
| кг | 2 | 790 |
| м2 | 2 | 490 |
| уп | 2 | 340 |

### Загальні підсумки

Метод `Totals()` обчислює кількість товарів, сумарний і середній залишок, а також максимальне значення.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-sum

Результат тестування:

- кількість товарів: 21;
- загальний залишок: 7744;
- середній залишок: 368,76;
- максимальний залишок: 4200.

## Відкладене виконання LINQ

У LINQ запит, побудований через `Where()`, зазвичай виконується під час перебору результатів, а не в момент оголошення запиту.

Для демонстрації використовується команда:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-deferred

У програмі створюється запит для відбору товарів із кількістю менше 10. Після додавання тимчасового товару повторне виконання запиту враховує зміну вихідної колекції.

Виклик `ToList()` створює знімок результату. Після очищення початкової колекції елементи вже матеріалізованого списку залишаються доступними.

## Додаткові завдання

### 1. Об'єднання колекцій через GroupJoin

Створено DTO `StockMovement` для демонстрації переміщень товарів та `ProductMovementSummary` для результатів звіту.

Метод `GroupJoinMovements()` об'єднує колекцію товарів із колекцією переміщень за SKU.

Для кожного товару обчислюються:

- поточний залишок;
- кількість переміщень;
- сумарна зміна кількості.

Товари без переміщень також залишаються у звіті. Для них кількість переміщень і сумарна зміна дорівнюють нулю.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-join

Перевірено демонстраційні дані:

| SKU | Переміщень | Сумарна зміна |
|---|---:|---:|
| SKU-001 | 2 | +15 |
| SKU-003 | 1 | -100 |
| SKU-019 | 1 | +2 |

Переміщення використовуються лише для демонстрації роботи `GroupJoin` і не записуються до основного сховища.

### 2. Власний метод розширення TopBy

У файлі `EnumerableReportExtensions.cs` реалізовано узагальнений метод розширення:

`TopBy<T>(this IEnumerable<T> source, Func<T, int> keySelector, int count, Func<T, string>? tieBreaker = null)`

Метод сортує елементи за числовим ключем у порядку спадання, за потреби застосовує додатковий критерій сортування та повертає перші N елементів.

Метод використовується у двох звітах:

- `TopByQuantity()` — рейтинг товарів за залишком;
- `TopUnits()` — рейтинг одиниць вимірювання за сумарною кількістю.

Команда запуску другого звіту:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-top-units

Результат:

| Одиниця | Кількість товарів | Загальний залишок |
|---|---:|---:|
| шт | 8 | 4693 |
| м | 3 | 1258 |
| кг | 2 | 790 |

### 3. Методний синтаксис і синтаксис запитів LINQ

Реалізовано два варіанти групування товарів за одиницями вимірювання.

**Методний синтаксис** використовує ланцюжок методів `GroupBy()`, `Select()` та `OrderByDescending()`.

**Синтаксис запитів** використовує конструкції `from`, `group`, `into`, `let`, `orderby` та `select`.

Для другого варіанта створено метод `ByUnitQuerySyntax()`.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-groups-query

Обидва варіанти формують однакові результати групування.

Методний синтаксис зручний для послідовного комбінування операцій. Синтаксис запитів може бути наочнішим, коли запит містить групування, проміжні змінні та кілька логічних кроків.

### 4. Вимірювання продуктивності через Stopwatch

У файлі `ReportBenchmark.cs` реалізовано тест продуктивності для 100 000 згенерованих товарів.

Порівнюються два варіанти обробки:

1. `Where()` → `Select()` → `Sum()` без проміжного списку.
2. `Where()` → `ToList()` → `Select()` → `Sum()` із проміжним списком.

Для вимірювання часу використовується `Stopwatch`. Перед вимірюваннями виконується попередній запуск обох варіантів, а результати усереднюються за п'ятьма вимірюваннями.

Команда запуску:

dotnet run --project src/Cli/Cli.csproj --framework net8.0 -- report-benchmark

Результати одного запуску:

| Варіант | Середній час |
|---|---:|
| Без проміжного ToList() | 1,469 мс |
| З проміжним ToList() | 3,877 мс |

Контрольна сума обох варіантів:

249750000

У цьому запуску варіант без проміжного `ToList()` виконався приблизно у 2,64 раза швидше. Проміжний список потребує додаткового виділення пам'яті. Час виконання залежить від апаратного забезпечення та умов запуску.

## Перевірка

Збірка рішення для .NET 8:

dotnet build CrossApp.sln --framework net8.0

Результат:

Build succeeded with 1 warning(s)

Збірка проєктів Core та Cli завершилася успішно.

Під час відновлення пакетів виникало попередження `NU1900`, пов'язане з недоступністю джерела даних про вразливості NuGet за адресою `https://api.nuget.org/v3/index.json`. Воно не завадило збірці та запуску звітів.

Перевірено:

- фільтрацію й сортування товарів;
- проєкцію в DTO звіту;
- формування ТОП-N;
- групування та агрегати;
- відкладене виконання LINQ;
- об'єднання колекцій через `GroupJoin`;
- повторне використання власного `TopBy<T>`;
- еквівалентність двох синтаксисів групування;
- порівняння часу виконання двох варіантів LINQ.

## Висновок

У лабораторній роботі реалізовано набір LINQ-звітів для предметної області «Склад». Використано фільтрацію, сортування, проєкцію, групування, агрегатні операції та відкладене виконання запитів.

Додатково реалізовано об'єднання колекцій через `GroupJoin`, власний метод розширення `TopBy<T>`, два варіанти синтаксису LINQ та тест продуктивності через `Stopwatch`.

Збірка для .NET 8 і всі перевірені команди завершилися успішно. Експеримент із 100 000 записів показав, що в конкретному запуску варіант без проміжного `ToList()` був швидшим, а контрольні суми обох варіантів збіглися.
## Лабораторна робота № 8 - async/await, скасування, доменні винятки, unit-тести Core

## 1. Мета роботи

Ознайомитися з асинхронним програмуванням у .NET, навчитися використовувати `async/await`, `Task`, `IAsyncEnumerable<T>`, `CancellationToken` та `IProgress<T>`. Реалізувати асинхронний імпорт даних, обробку помилок і перевірку функціональності за допомогою модульних тестів.

## 2. Структура проєкту

```text
CrossApp/
├── src/
│   ├── Cli/
│   │   └── Program.cs
│   └── Core/
│       ├── Abstractions/
│       │   └── ICatalogImporter.cs
│       ├── Domain/
│       ├── Dto/
│       ├── Events/
│       ├── Import/
│       ├── Notifications/
│       ├── Reports/
│       ├── Services/
│       │   └── CatalogService.cs
│       ├── Storage/
│       │   └── JsonCatalogImporter.cs
│       └── DomainException.cs
├── tests/
│   └── Core.Tests/
│       ├── CatalogServiceTests.cs
│       ├── ReportServiceTests.cs
│       └── ImportTests.cs
├── data/
│   ├── catalog.json
│   └── products.json
├── CrossApp.sln
└── README.md
```

## 3. Реалізовані можливості

### Асинхронний імпорт

Для завантаження товарів із JSON-файлу реалізовано методи `LoadAsync` та `StreamAsync`.

- `async/await` — асинхронне виконання операцій.
- `Task<IReadOnlyList<Product>>` — повернення списку завантажених товарів.
- `IAsyncEnumerable<Product>` — потокове отримання товарів.
- `await foreach` — послідовна обробка асинхронного потоку.

### Скасування операцій і тайм-аут

Реалізовано підтримку `CancellationToken`, яка дозволяє скасувати імпорт. Для об'єднання токена користувача та токена тайм-ауту використовується `CancellationTokenSource.CreateLinkedTokenSource`.

Якщо час виконання перевищує встановлене обмеження, генерується `TimeoutException`.

### Відображення прогресу

Для повідомлення про хід імпорту використовується `IProgress<int>`. У консольному застосунку відображається відсоток виконання операції.

### Обробка помилок

Реалізовано обробку:
- `ArgumentException` — некоректні вхідні аргументи;
- `DomainException` — порушення правил предметної області;
- `OperationCanceledException` — скасування операції;
- `TimeoutException` — перевищення часу очікування;
- `JsonException` — помилки формату JSON;
- `FileNotFoundException` — відсутність файлу;
- `IOException` — помилки введення-виведення.

## 4. Запуск проєкту

Відкрити PowerShell у кореневій папці проєкту:

```powershell
cd C:\Users\dmytr\CrossApp
```

Відновити залежності:

```powershell
dotnet restore
```

Зібрати рішення:

```powershell
dotnet build
```

Запустити консольний застосунок:

```powershell
dotnet run --project src/Cli
```

## 5. Імпорт даних

Запуск імпорту з використанням файлового сховища:

```powershell
dotnet run --project src/Cli -- import --file
```

Встановлення тайм-ауту 30 секунд:

```powershell
dotnet run --project src/Cli -- import --file --timeout-seconds 30
```

Під час імпорту виводиться інформація про прогрес, кількість доданих товарів і загальну кількість товарів у каталозі.

Для скасування операції користувач може натиснути `Ctrl+C`.

## 6. Модульне тестування

Запуск усіх тестів:

```powershell
dotnet test
```

Тестами перевіряються:
- додавання товарів та пропуск дублікатів;
- обробка некоректних записів JSON;
- реакція на скасований токен;
- повідомлення про прогрес імпорту;
- обробка тайм-ауту;
- робота каталогу та формування звітів.

### Результати тестування

```text
Test summary: total: 12; failed: 0; succeeded: 12; skipped: 0
Build succeeded.
```

Усі 12 автоматизованих тестів завершилися успішно.

## 7. Аналіз покриття коду

Для збору даних про покриття тестами виконано:

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

Для формування текстового звіту використано ReportGenerator:

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

```powershell
reportgenerator "-reports:tests\**\coverage.cobertura.xml" "-targetdir:coverage-report" "-reporttypes:TextSummary"
```

Основні результати:

| Показник | Результат |
|---|---:|
| Покриття рядків | 25,4% |
| Покриття гілок | 17,3% |
| Покриття методів | 29% |
| Кількість покритих рядків | 244 |
| Загальна кількість рядків для покриття | 959 |

Найкраще протестовані компоненти:
- `JsonCatalogImporter` — 87%;
- `CatalogService` — 74,4%;
- `EnumerableReportExtensions` — 93,3%;
- `Product` — 63,3%;
- `ReportService` — 51,7%.

Частина класів попередніх лабораторних робіт не має тестового покриття, оскільки основна увага приділялася перевірці асинхронного імпорту, обробки помилок, скасування та звітів.

## 8. Використані технології

- C#;
- .NET 8 / .NET 10;
- `async/await`;
- `Task`;
- `IAsyncEnumerable<T>`;
- `CancellationToken`;
- `IProgress<T>`;
- System.Text.Json;
- xUnit;
- Coverlet;
- ReportGenerator;
- Git.

## 9. Висновок

У лабораторній роботі реалізовано асинхронний і потоковий імпорт товарів із JSON-файлу, підтримку скасування операцій, тайм-ауту та відображення прогресу. Створено модульні тести для перевірки основних компонентів застосунку. Усі 12 тестів пройшли успішно. Додатково виконано аналіз покриття коду тестами. Отримані результати підтверджують працездатність реалізованих можливостей.
## Лабораторна робота № 9 - Шляхи, JSON, конфігурація та Secrets

### 1. Мета роботи

Забезпечити кросплатформність застосунку шляхом усунення жорстко заданих абсолютних шляхів, реалізувати завантаження конфігурації з `appsettings.json` та її перевизначення змінними середовища й аргументами командного рядка.

Реалізувати збереження каталогу товарів у форматі JSON, експорт даних у JSON і CSV, а також захист конфіденційних даних за допомогою механізму User Secrets.

### 2. Технології та засоби розробки

- C# та .NET 8 / .NET 10.
- Microsoft.Extensions.Configuration.
- Microsoft.Extensions.Configuration.Json.
- Microsoft.Extensions.Configuration.EnvironmentVariables.
- Microsoft.Extensions.Configuration.Binder.
- Microsoft.Extensions.Configuration.UserSecrets.
- Microsoft.Extensions.Configuration.CommandLine.
- System.Text.Json.
- xUnit.
- Visual Studio Code / Visual Studio.
- Git.

### 3. Структура проєкту

```text
CrossApp/
├── src/
│   ├── Core/
│   │   ├── Abstractions/
│   │   │   └── ICatalogStore.cs
│   │   ├── Configuration/
│   │   │   └── AppOptions.cs
│   │   ├── Domain/
│   │   │   └── Product.cs
│   │   ├── Services/
│   │   │   └── CatalogService.cs
│   │   └── Storage/
│   │       ├── FileCatalogStore.cs
│   │       └── StoreFactory.cs
│   │
│   └── Cli/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── Cli.csproj
│
├── tests/
│   └── Core.Tests/
│       ├── CatalogServiceTests.cs
│       ├── FileCatalogStoreTests.cs
│       ├── ImportTests.cs
│       └── ReportServiceTests.cs
│
├── CrossApp.sln
├── .gitignore
└── README.md
```

Каталог `data` створюється автоматично під час виконання програми та не додається до Git.

### 4. Реалізований функціонал

#### 4.1. Кросплатформна робота зі шляхами

Для формування шляхів використовується `Path.Combine()` замість ручного об'єднання рядків із роздільниками каталогів.

Для отримання повного шляху застосовується `Path.GetFullPath()`, а як базовий каталог використовується `AppContext.BaseDirectory`.

Приклад:

```csharp
var root = Path.IsPathRooted(DataPath)
    ? DataPath
    : Path.Combine(baseDirectory, DataPath);

Directory.CreateDirectory(root);

return Path.GetFullPath(
    Path.Combine(root, FileName));
```

Такий підхід дозволяє уникнути залежності від операційної системи та поточного робочого каталогу.

#### 4.2. Конфігурація застосунку

Основні налаштування зберігаються у файлі `appsettings.json`.

Приклад конфігурації:

```json
{
  "Storage": {
    "DataPath": "data",
    "FileName": "catalog.json",
    "Format": "json"
  },
  "EnvironmentName": "Production",
  "Logging": {
    "MinimumLevel": "Information"
  }
}
```

Для середовища розробки використовується окремий файл `appsettings.Development.json`, у якому можна встановити детальніший рівень журналювання.

Конфігурація прив'язується до класу `AppOptions` за допомогою `config.Get<AppOptions>()`.

#### 4.3. Джерела конфігурації

У програмі використовується послідовне завантаження налаштувань:

1. `appsettings.json`;
2. `appsettings.Development.json` або інший файл відповідного середовища;
3. User Secrets;
4. змінні середовища з префіксом `CROSSAPP_`;
5. аргументи командного рядка.

Якщо один параметр визначений у декількох джерелах, перевагу має значення з джерела, підключеного пізніше.

#### 4.4. Таблиця параметрів конфігурації

| Параметр | Призначення | Приклад |
|---|---|---|
| `Storage:DataPath` | Каталог збереження даних | `data` |
| `Storage:FileName` | Назва JSON-файлу | `catalog.json` |
| `Storage:Format` | Формат експорту | `json` або `csv` |
| `EnvironmentName` | Середовище виконання | `Development` |
| `Logging:MinimumLevel` | Мінімальний рівень журналювання | `Information` |
| `Integration:ApiKey` | Конфіденційний API-ключ | Зберігається у User Secrets |

#### 4.5. Перевизначення змінними середовища

Для вкладених параметрів конфігурації двокрапка замінюється подвійним підкресленням.

Приклад для PowerShell:

```powershell
$env:CROSSAPP_Storage__DataPath = "C:\CrossAppTest"
dotnet run --project src/Cli
```

Окремо підтримується спрощена змінна:

```powershell
$env:CROSSAPP_DATA_PATH = "C:\CrossAppTest"
dotnet run --project src/Cli
```

Для Bash:

```bash
export CROSSAPP_Storage__DataPath=/tmp/CrossAppTest
dotnet run --project src/Cli
```

Також можна передати шлях через аргумент командного рядка:

```powershell
dotnet run --project src/Cli -- --data-path=C:\CrossAppTest --file report-sum
```

Аргумент командного рядка має найвищий пріоритет серед підключених джерел конфігурації.

#### 4.6. Захист конфіденційних даних

Для зберігання API-ключа використовується механізм .NET User Secrets.

Ініціалізація:

```powershell
dotnet user-secrets init --project src/Cli
```

Додавання секрету:

```powershell
dotnet user-secrets set "Integration:ApiKey" "<your-api-key>" --project src/Cli
```

Перегляд секретів:

```powershell
dotnet user-secrets list --project src/Cli
```

У програмі значення отримується через:

```csharp
var apiKey = config["Integration:ApiKey"];
```

У консоль виводиться лише інформація про наявність ключа, а не саме значення.

User Secrets зберігаються поза репозиторієм у профілі користувача. На Windows це каталог:

```text
%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json
```

Секрети не повинні зберігатися у файлах конфігурації, які додаються до Git.

#### 4.7. Збереження каталогу у JSON

`FileCatalogStore` реалізує інтерфейс `ICatalogStore` та забезпечує збереження колекції товарів у JSON-файлі.

Для серіалізації використовується `System.Text.Json`.

Дані зберігаються через DTO з такими полями:

- `Id`;
- `Sku`;
- `Name`;
- `Unit`;
- `Quantity`.

Для запису використовується тимчасовий файл із розширенням `.tmp`, після чого він переміщується на місце основного файлу за допомогою `File.Move()`.

Це дозволяє зменшити ризик пошкодження основного JSON-файлу під час запису.

Для зручного читання українського тексту налаштовано `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`.

#### 4.8. Експорт каталогу

Реалізовано експорт усієї колекції товарів у двох форматах:

- JSON;
- CSV.

Формат задається параметром `Storage:Format`.

Приклад:

```json
{
  "Storage": {
    "Format": "json"
  }
}
```

Для CSV:

```json
{
  "Storage": {
    "Format": "csv"
  }
}
```

Для обох форматів використовується спільний інтерфейс експорту `ICatalogExporter`, а конкретна реалізація вибирається фабрикою залежно від налаштування.

Команда експорту:

```powershell
dotnet run --project src/Cli -- export
```

Результат зберігається у каталозі даних:

```text
data/catalog-export.json
```

або:

```text
data/catalog-export.csv
```

### 5. Валідація конфігурації

Під час запуску перевіряються основні параметри:

- `Storage:DataPath` не повинен бути порожнім;
- `Storage:FileName` повинен мати розширення `.json`;
- `Storage:Format` повинен містити `json` або `csv`.

У разі некоректних налаштувань програма виводить зрозуміле повідомлення та завершується з кодом `2`, без необробленого винятку.

### 6. Тестування

Для перевірки роботи файлового сховища створено `FileCatalogStoreTests`.

Тест перевіряє:

1. Створення тимчасового каталогу через `Path.GetTempPath()`.
2. Додавання товару до `FileCatalogStore`.
3. Створення нового екземпляра сховища.
4. Завантаження збереженого товару через `List()`.
5. Порівняння отриманого товару з початковим.
6. Видалення тимчасового каталогу через `Dispose()`.

Запуск тестів:

```powershell
dotnet test
```

### 7. Команди для збирання та запуску

Перехід до каталогу проєкту:

```powershell
cd C:\Users\dmytr\CrossApp
```

Очищення попередніх результатів:

```powershell
dotnet clean
```

Збирання рішення:

```powershell
dotnet build
```

Запуск тестів:

```powershell
dotnet test
```

Запуск застосунку:

```powershell
dotnet run --project src/Cli
```

Запуск команди експорту:

```powershell
dotnet run --project src/Cli -- export
```

Перевірка коду завершення:

```powershell
$LASTEXITCODE
```

### 8. Результати виконання

Під час перевірки лабораторної роботи було виконано очищення, збирання рішення та запуск модульних тестів.

Результати:

| Перевірка | Результат |
|---|---|
| `dotnet clean` | Успішно |
| `dotnet build` | Успішно |
| Збирання Core для .NET 8 | Успішно |
| Збирання Core для .NET 10 | Успішно |
| Збирання Cli для .NET 8 | Успішно |
| Збирання Cli для .NET 10 | Успішно |
| `dotnet test` | 14 тестів пройшли |
| Перевірка валідації конфігурації | Код завершення 2 |
| Звичайний запуск CLI | Успішно |
| Експорт JSON | Успішно |
| Експорт CSV | Успішно |
| `FileCatalogStoreTests` | 1 тест пройшов |

Під час збірки з'являлося попередження `NU1900`, пов'язане з неможливістю отримати дані про вразливості пакетів із NuGet. Воно не завадило успішному збиранню проєкту та виконанню тестів.

### 9. Додаткові завдання

Реалізовано всі чотири додаткові завдання:

1. Перевірка конфігурації на старті з кодом завершення `2` у разі помилки.
2. Підтримка аргументу `--data-path=...` через `AddCommandLine`.
3. Експорт у JSON та CSV через спільний інтерфейс.
4. Тестування `FileCatalogStore` з використанням тимчасового каталогу та очищенням через `Dispose()`.

### 10. Висновок

У результаті виконання лабораторної роботи №9 було вдосконалено архітектуру CrossApp для забезпечення кросплатформності та безпечнішого керування налаштуваннями.

Усунено залежність від жорстко заданих шляхів, реалізовано конфігурацію через `appsettings.json`, змінні середовища, User Secrets та аргументи командного рядка. Файлове сховище забезпечує збереження каталогу товарів у форматі JSON з атомарним записом. Також реалізовано експорт даних у JSON і CSV та перевірено роботу файлового сховища модульним тестом.

Збирання проєкту завершилося успішно для .NET 8 і .NET 10. Усі 14 модульних тестів пройшли успішно.

Отже, поставлену мету лабораторної роботи досягнуто.# Лабораторна робота №10
## Лабораторна робота № 10 - Minimal API: CRUD над Core, валідація, OpenAPI (Scalar)

## 1. Мета роботи

Ознайомитися з розробкою REST API за допомогою ASP.NET Core Minimal API, реалізувати CRUD-операції для керування товарами, налаштувати маршрутизацію, валідацію даних, обробку помилок і тестування API.

## 2. Використані технології

- C#;
- .NET 10;
- ASP.NET Core Minimal API;
- FluentValidation;
- Scalar UI;
- OpenAPI;
- xUnit;
- Microsoft.AspNetCore.Mvc.Testing;
- Dependency Injection (DI).

## 3. Структура проєкту

```text
CrossApp/
│
├── src/
│   ├── Api/
│   │   ├── Contracts/
│   │   │   └── SaveProductRequest.cs
│   │   ├── Exceptions/
│   │   │   └── DomainExceptionHandler.cs
│   │   ├── Validation/
│   │   │   ├── SaveProductRequestValidator.cs
│   │   │   └── ValidationFilter.cs
│   │   ├── Program.cs
│   │   └── Api.csproj
│   │
│   ├── Core/
│   │   └── Core.csproj
│   │
│   └── Cli/
│
├── tests/
│   ├── Core.Tests/
│   └── Api.Tests/
│       ├── Exceptions/
│       │   └── DomainExceptionHandlerTests.cs
│       └── UnitTest1.cs
│
├── CrossApp.sln
└── README.md
```

## 4. Реалізовані API-маршрути

| Метод | Маршрут | Призначення |
|---|---|---|
| GET | `/` | Перевірка стану API |
| GET | `/api/products` | Отримання списку товарів |
| GET | `/api/products/{id}` | Отримання товару за ID |
| POST | `/api/products` | Створення товару |
| PUT | `/api/products/{id}` | Оновлення товару |
| DELETE | `/api/products/{id}` | Видалення товару |

### Пагінація та пошук

Для отримання списку товарів підтримуються параметри:

- `page` — номер сторінки;
- `pageSize` — кількість товарів на сторінці;
- `search` — пошук за назвою або SKU.

Приклад:

```http
GET /api/products?page=1&pageSize=5&search=API
```

Відповідь містить список товарів, загальну кількість записів, номер сторінки та розмір сторінки.

## 5. Додаткові завдання

### 5.1. Пагінація та пошук

Реалізовано отримання товарів частинами з можливістю пошуку за назвою або SKU. Додано перевірку допустимих значень параметрів сторінки та її розміру.

### 5.2. Валідація за допомогою FluentValidation

Створено `SaveProductRequestValidator` для перевірки обов'язкових полів, максимальної довжини рядків і допустимого значення кількості товару.

Реалізовано універсальний `ValidationFilter<T>`, який автоматично перевіряє запити POST і PUT. У разі помилок API повертає `400 Bad Request` із повідомленнями про порушення правил валідації.

### 5.3. Обробка DomainException

Створено `DomainExceptionHandler`, який реалізує інтерфейс `IExceptionHandler`.

У разі виникнення `DomainException` формується відповідь із кодом `409 Conflict` та описом помилки у форматі Problem Details.

### 5.4. Інтеграційні тести

Створено окремий проєкт `Api.Tests`.

За допомогою `WebApplicationFactory` перевіряється:
- створення товару через POST;
- повернення статусу `201 Created`;
- наявність заголовка `Location`;
- отримання створеного товару через GET.

Окремо створено тест для перевірки `DomainExceptionHandler`.

## 6. Dependency Injection

У застосунку використовуються такі терміни життя сервісів:

| Реєстрація | Час життя | Призначення |
|---|---|---|
| `AddSingleton` | Увесь час роботи застосунку | Спільне сховище товарів |
| `AddScoped` | Один HTTP-запит | Сервіс каталогу |
| `AddScoped` | Один HTTP-запит | Валідатор запиту |

Сховище `InMemoryCatalogStore` зареєстровано як Singleton, а `CatalogService` і `SaveProductRequestValidator` — як Scoped.

## 7. Запуск застосунку

Відкрити PowerShell у кореневій папці проєкту:

```powershell
cd C:\Users\dmytr\CrossApp
```

Відновити залежності:

```powershell
dotnet restore
```

Зібрати проєкт:

```powershell
dotnet build
```

Запустити API:

```powershell
dotnet run --project .\src\Api\Api.csproj
```

Для перегляду документації та тестування маршрутів у режимі розробки відкрити Scalar UI за адресою:

```text
http://localhost:5000/scalar
```

Фактичну адресу та порт можна перевірити у виводі запуску ASP.NET Core.

## 8. Приклади запитів

### Створення товару (POST)

```powershell
curl.exe -X POST "http://localhost:5000/api/products" `
  -H "Content-Type: application/json" `
  -d '{
    "sku": "API-001",
    "name": "Тестовий товар",
    "unit": "шт.",
    "quantity": 10
  }'
```

Очікуваний результат: `201 Created`.

### Перевірка валідації (400 Bad Request)

```powershell
curl.exe -X POST "http://localhost:5000/api/products" `
  -H "Content-Type: application/json" `
  -d '{
    "sku": "",
    "name": "",
    "unit": "",
    "quantity": 0
  }'
```

Очікуваний результат: `400 Bad Request` із повідомленнями про помилки валідації.

### Отримання списку товарів

```powershell
curl.exe "http://localhost:5000/api/products?page=1&pageSize=5"
```

### Отримання товару за ID

```powershell
curl.exe "http://localhost:5000/api/products/ID_ТОВАРУ"
```

### Видалення товару

```powershell
curl.exe -X DELETE "http://localhost:5000/api/products/ID_ТОВАРУ"
```

## 9. Тестування

Запустити інтеграційні тести API:

```powershell
dotnet test .\tests\Api.Tests\Api.Tests.csproj
```

Запустити всі тести рішення:

```powershell
dotnet test
```

За результатами перевірки:

- інтеграційні тести API пройшли успішно;
- тестування обробника DomainException пройшло успішно;
- загальна кількість успішних тестів — 15;
- помилок — 0;
- пропущених тестів — 0.

Загальна збірка рішення:

```powershell
dotnet build
```

Результат: `Build succeeded`.

## 10. Висновок

У лабораторній роботі №10 реалізовано REST API на основі ASP.NET Core Minimal API для керування товарами. Створено CRUD-маршрути, реалізовано пагінацію та пошук, валідацію запитів за допомогою FluentValidation, обробку доменних винятків і інтеграційне тестування.

Для документування та перевірки API використано OpenAPI та Scalar UI. Усі 15 тестів рішення пройшли успішно, а загальна збірка завершилася без помилок.
## Лабораторна робота № 11. Використання Entity Framework Core та SQLite

### Мета роботи

Ознайомитися з використанням Entity Framework Core для роботи з реляційними базами даних, реалізувати збереження даних у SQLite та забезпечити їхню постійність між запусками застосунку.

### Виконання роботи

У межах лабораторної роботи реалізовано шар `Infrastructure`, який відповідає за взаємодію з базою даних. Збережено розділення відповідальності між компонентами застосунку:

- `Core` — доменна модель, бізнес-логіка та інтерфейси;
- `Infrastructure` — реалізація доступу до даних за допомогою Entity Framework Core;
- `Api` — HTTP API та реєстрація залежностей.

Для зберігання даних використано SQLite. Файл бази даних розташований за шляхом `src/Api/data/app.db`.

Створено класи зберігання:
- `ProductRow` — запис товару;
- `BatchRow` — запис партії товару.

Між товарами та партіями налаштовано зв'язок «один до багатьох». Для SKU налаштовано унікальний індекс, а для зв'язку партії з товаром — каскадне видалення.

Створено `AppDbContext`, у якому конфігурацію таблиць, ключів, обов'язкових полів, обмежень довжини та зв'язків визначено через Fluent API.

Реалізовано `EfCatalogStore`, який реалізує інтерфейс `ICatalogStore` та забезпечує отримання, додавання, оновлення й видалення товарів. Реєстрацію контексту бази даних і сховища винесено в метод `AddInfrastructure`.

### Міграції бази даних

Для створення структури бази даних використано міграцію `InitialCreate`.

Створення наступної міграції:

```powershell
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/Api --output-dir Migrations
```

Застосування міграцій:

```powershell
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

### Перевірка роботи
Після запуску API було додано тестовий товар із SKU SQL-001. Запит GET підтвердив наявність товару в каталозі.

Після зупинки та повторного запуску API товар залишився в базі даних. Це підтвердило постійне збереження даних у SQLite.

Також перевірено обробку спроби додати товар із уже наявним SKU. API повертає HTTP 409 Conflict замість внутрішньої помилки сервера.

### Перевірка тестів
Для перевірки працездатності рішення виконано:

```powershell
dotnet test .\CrossApp.sln
```

Результат: успішно пройшли всі 16 тестів, помилок немає.
### Висновок
Під час виконання лабораторної роботи № 11 реалізовано збереження даних застосунку CrossApp у SQLite за допомогою Entity Framework Core. Створено контекст бази даних, моделі зберігання, налаштовано зв'язки між таблицями та реалізовано CRUD-операції. Перевірено збереження даних після перезапуску API та обробку конфлікту унікального SKU. Усі 16 автоматизованих тестів пройшли успішно.

## Лабораторна робота № 12. Blazor-клієнт до власного API

### 1. Мета роботи

Створити вебінтерфейс для роботи з товарами складу на основі наявного ASP.NET Core API. Реалізувати перегляд, створення, редагування та видалення товарів, пошук, сортування, клієнтську валідацію та обробку помилок HTTP-запитів.

### 2. Використані технології

- C#;
- .NET 10;
- Blazor Web App;
- Interactive Server;
- ASP.NET Core Minimal API;
- HttpClient;
- Entity Framework Core;
- SQLite;
- DataAnnotations;
- CancellationToken;
- xUnit;
- Git та GitHub.

### 3. Архітектура проєкту

У межах лабораторної роботи створено окремий проєкт `Web`, який взаємодіє з API через HTTP-запити.

Основні компоненти:

- `Api` — серверна частина, яка обробляє HTTP-запити та взаємодіє з базою даних;
- `Web` — Blazor-клієнт для роботи з товарами;
- `Contracts` — спільні типи передачі даних;
- `Infrastructure` — доступ до SQLite через Entity Framework Core;
- `Core` — доменна модель і бізнес-логіка.

Схема взаємодії:

```text
Користувач
    |
    v
Blazor Web (Interactive Server)
    |
    | HttpClient
    v
ASP.NET Core API
    |
    v
Core / Infrastructure
    |
    v
SQLite
```

Web не має прямої залежності від Infrastructure та не звертається безпосередньо до бази даних.

### 4. Реалізований функціонал

#### 4.1. Перегляд товарів

Створено сторінку `/products`, яка отримує список товарів через API та відображає його у вигляді таблиці.

Відображаються:
- артикул SKU;
- назва товару;
- кількість;
- одиниця вимірювання;
- примітка;
- доступні дії.

Передбачено індикатор завантаження, повідомлення про порожній список і повідомлення про недоступність API.

#### 4.2. Створення та редагування

Реалізовано форми для створення та редагування товарів.

Маршрути:

```text
/products/new
/products/edit/{id}
```

Для форм використано `EditForm`, `DataAnnotationsValidator` та `ValidationMessage`.

Під час збереження:
- новий товар надсилається через POST;
- наявний товар оновлюється через PUT;
- після успішного збереження виконується повернення до списку товарів.

Клієнтська валідація забезпечує зручність роботи, а остаточну перевірку даних виконує API.

#### 4.3. Обробка помилок

Реалізовано відображення повідомлень про помилки:
- `400 Bad Request` — помилки валідації;
- `404 Not Found` — товар не знайдено;
- `409 Conflict` — конфлікт даних, наприклад повторний SKU;
- недоступність API — повідомлення про неможливість підключення.

#### 4.4. Видалення товарів

Додано кнопку видалення з підтвердженням через JavaScript `confirm()`.

Після підтвердження виконується DELETE-запит до API, після чого список оновлюється.

Якщо користувач скасовує підтвердження, товар залишається у списку.

#### 4.5. Пошук і сортування

Реалізовано пошук товарів за назвою або SKU.

Підтримується сортування за:
- назвою;
- артикулом SKU;
- кількістю.

Напрямок сортування:
- за зростанням;
- за спаданням.

Пошук і сортування виконуються на стороні API.

### 5. Спільний проєкт Contracts

Створено бібліотеку класів `Contracts`, яка містить спільні типи передачі даних:

- `ProductDto`;
- `WarehouseDto`;
- `SaveProductRequest`.

Проєкти Core, Api та Web використовують спільні контракти.

Це дозволяє уникнути дублювання DTO та підтримувати узгоджену структуру даних між компонентами.

Проєкт `Contracts` налаштовано для цільових платформ `net8.0` і `net10.0`.

### 6. Налаштування HttpClient

У Web створено типізований клієнт `ProductsApiClient`.

Реєстрація виконується через `AddHttpClient`, а базова адреса API зчитується з конфігурації.

Файл `src/Web/appsettings.json`:

```json
{
  "Api": {
    "BaseUrl": "http://localhost:5080"
  }
}
```

Таким чином, адреса API не прописується безпосередньо у Razor-компонентах.

### 7. Режим Blazor та CORS

Для вебзастосунку використано режим `Interactive Server`.

Компоненти виконуються на сервері, а взаємодія з браузером відбувається через механізм Blazor Server.

HTTP-запити від Web до API виконуються серверним `HttpClient`, тому браузерний механізм CORS не потрібен для цього способу взаємодії.

Додатково в API налаштовано політику CORS із параметром `Cors:WebOrigin`, що дозволяє підготувати API до використання окремого браузерного клієнта, наприклад Blazor WebAssembly.

CORS не є заміною автентифікації, авторизації або валідації даних.

### 8. Скасування HTTP-запитів

Для завантаження списку товарів реалізовано механізм `CancellationTokenSource`.

Перед початком нового завантаження попередній запит скасовується.

Токен передається до методу `ProductsApiClient.ListAsync()`.

Це дозволяє уникнути одночасного виконання застарілих запитів і оновлення інтерфейсу результатами неактуального запиту.

Скасування обробляється через `OperationCanceledException`.

### 9. Додаткові завдання

Реалізовано чотири додаткові завдання:

1. Видалення товарів із підтвердженням користувача.
2. Пошук і сортування товарів на стороні API.
3. Винесення спільних DTO та запитів до окремого проєкту `Contracts`.
4. Скасування попереднього HTTP-запиту за допомогою `CancellationTokenSource`.

### 10. Запуск застосунків

Для запуску необхідно відкрити два вікна PowerShell у кореневому каталозі проєкту.

Перше вікно — запуск API:

```powershell
dotnet run --project .\src\Api
```

API працює за адресою:

```text
http://localhost:5080
```

Друге вікно — запуск Web:

```powershell
dotnet run --project .\src\Web --urls http://localhost:5090
```

Вебінтерфейс доступний за адресою:

```text
http://localhost:5090/products
```

### 11. Перевірка роботи

Виконано перевірку основних сценаріїв:

| Перевірка | Результат |
|---|---|
| Збірка рішення `dotnet build` | Успішно |
| Перегляд товарів | Працює |
| Створення товару | Працює |
| Редагування товару | Працює |
| Клієнтська валідація | Працює |
| Обробка конфлікту SKU | Працює |
| Обробка недоступності API | Працює |
| Видалення з підтвердженням | Працює |
| Пошук за назвою та SKU | Працює |
| Сортування за трьома параметрами | Працює |
| Скасування попереднього запиту | Реалізовано |
| `dotnet test` | 16 тестів пройшли |

Результат тестування:

```text
Test summary:
total: 16
failed: 0
succeeded: 16
skipped: 0
```

### 12. Висновок

У лабораторній роботі №12 створено Blazor Web-клієнт для взаємодії з власним ASP.NET Core API. Реалізовано перегляд, створення, редагування та видалення товарів, пошук і сортування, клієнтську валідацію та обробку помилок HTTP-запитів.

Додатково створено спільний проєкт `Contracts`, налаштовано типізований `HttpClient`, політику CORS та механізм скасування попередніх запитів.

Перевірка збірки завершилася успішно. Усі 16 автоматизованих тестів пройшли без помилок.

## Лабораторна робота № 13 — Рефакторинг за шарами, контракти API, .editorconfig

### 1. Мета роботи

Виконати рефакторинг архітектури CrossApp, розділити доменну логіку, інфраструктуру та API за окремими шарами, уніфікувати формат HTTP-помилок за допомогою ProblemDetails і налаштувати єдині правила оформлення коду.

### 2. Архітектура проєкту

Проєкт поділено на такі компоненти:

- `Core` — доменна модель, бізнес-логіка, абстракції та внутрішні DTO;
- `Contracts` — контракти передачі даних між API та клієнтами;
- `Infrastructure` — реалізація доступу до SQLite через Entity Framework Core;
- `Api` — HTTP API, валідація запитів і перетворення доменних сутностей у DTO;
- `Cli` — консольний застосунок;
- `Web` — Blazor-клієнт, який взаємодіє з API через HTTP;
- `Core.Tests` і `Api.Tests` — автоматизовані тести.

### 3. Граф залежностей

```text
Infrastructure ──→ Core

Api ──────────────→ Core
Api ──────────────→ Infrastructure
Api ──────────────→ Contracts

Cli ──────────────→ Core

Web ──────────────→ Contracts
Web ── HTTP ──────→ Api
```

Основний принцип архітектури — залежності спрямовані до доменного ядра. Проєкт Core не має посилань на інші проєкти рішення та не залежить від Entity Framework Core, ASP.NET Core або HTTP-інфраструктури.

Infrastructure реалізує абстракції, визначені в Core. API відповідає за HTTP-взаємодію та використовує інфраструктурний шар для роботи з даними.

### 4. Відокремлення доменної моделі від контрактів API
Для усунення залежності Core від Contracts створено внутрішній тип CatalogProductData та клас ProductMapper.

Перетворення між доменною сутністю Product і внутрішнім DTO виконується у шарі Core.

Для передачі даних через HTTP використовується окремий ProductApiMapper, розташований у проєкті Api.

Таким чином, доменна модель не залежить від зовнішніх контрактів API.

### 5. Інфраструктурний шар
Реалізацію зберігання даних винесено до проєкту Infrastructure.

У ньому розташовано:
- AppDbContext;
- моделі зберігання;
- EfCatalogStore;
- реєстрацію залежностей;
- міграції Entity Framework Core.
Проєкт Infrastructure посилається на Core та реалізує його абстракції.

### 6. Єдиний формат помилок API — ProblemDetails
Для стандартизації HTTP-помилок використано формат ProblemDetails.

У API налаштовано:
- AddProblemDetails();
- AddExceptionHandler<DomainExceptionHandler>();
- UseExceptionHandler();
- UseStatusCodePages();
- Results.ValidationProblem() для помилок валідації;
- Results.Problem() для помилок, пов'язаних із відсутніми ресурсами.
Приклади відповідей:
```text
Помилка валідації — HTTP 400:
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": [
      "Назва товару є обов'язковою."
    ]
  }
}
```

Товар не знайдено — HTTP 404:
```text
{
  "title": "Товар не знайдено",
  "status": 404,
  "detail": "Товар із вказаним ідентифікатором не існує."
}
```

Конфлікт доменних даних — HTTP 409:
```text
{
  "title": "Conflict",
  "status": 409,
  "detail": "Опис причини конфлікту."
}
```

Фактичні значення detail залежать від причини помилки.

У середовищі Production не повинні повертатися stack trace та внутрішні технічні подробиці сервера.

### 7. Версіонування API
Маршрути роботи з товарами перенесено до версії v1:
```text
GET    /api/v1/products
GET    /api/v1/products/{id}
POST   /api/v1/products
PUT    /api/v1/products/{id}
DELETE /api/v1/products/{id}
```

Blazor-клієнт ProductsApiClient використовує відповідні маршрути /api/v1/products.

Для майбутніх несумісних змін контракту можна створити нову версію API, наприклад v2, зберігаючи сумісність із попередньою версією на перехідний період.

### 8. Налаштування стилю коду
У корені репозиторію створено .editorconfig.

Файл задає єдині правила:
- кодування UTF-8;
- завершення рядків CRLF;
- пробіли замість табуляції;
- відступи чотири пробіли для C#;
- обов'язкові модифікатори доступу;
- правила використання var;
- правила оформлення методів і властивостей;
- сортування директив using.
Також створено Directory.Build.props, який встановлює спільні параметри проєктів:
```text
<Project>
  <PropertyGroup>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

Це дозволяє використовувати єдині налаштування мови C#, nullable-контексту та обробки попереджень.

### 9. Архітектурний тест
У Core.Tests створено ArchitectureTests.

Тест перевіряє, що збірка Core не має прямих посилань на такі інфраструктурні компоненти:
- Microsoft.EntityFrameworkCore;
- Microsoft.AspNetCore;
- Microsoft.Extensions.Http;
- System.Net.Http.
Це допомагає контролювати незалежність доменного ядра від зовнішніх технологій.

### 10. Верстка та перевірка коду
Для перевірки форматування використовується команда:
```text
dotnet format .\CrossApp.sln --verify-no-changes
```

Для відновлення пакетів:
```text
dotnet restore .\CrossApp.sln
```

Для збірки з перетворенням попереджень на помилки:
```text
dotnet build .\CrossApp.sln -warnaserror
```

Для запуску автоматизованих тестів:
```text
dotnet test .\CrossApp.sln
```
### 11. Результати перевірки
Після виконання рефакторингу перевірено:
- відсутність посилань на інші проєкти у Core;
- залежність Infrastructure від Core;
- використання ProblemDetails для HTTP-помилок;
- маршрути API з версією v1;
- обробку помилок валідації та відсутніх ресурсів;
- роботу Blazor-клієнта через API;
- архітектурний тест;
- збірку всіх проєктів рішення.
Результат останнього запуску автоматизованих тестів:
```text
Total: 17
Failed: 0
Succeeded: 17
Skipped: 0
```
Збірка рішення з параметром -warnaserror завершилася успішно.

### 12. Висновок
У лабораторній роботі №13 виконано рефакторинг архітектури CrossApp із розділенням доменного, інфраструктурного та API-шарів. Усунуто залежність Core від проєкту Contracts, додано окремі механізми перетворення доменних сутностей і зовнішніх DTO.

Для API реалізовано єдиний формат помилок ProblemDetails, версіонування маршрутів v1 та обробку доменних конфліктів. Створено .editorconfig, Directory.Build.props і архітектурний тест.

Збірка завершилася без попереджень, усі 17 автоматизованих тестів пройшли успішно.
