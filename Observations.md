DI - щоб не писати

var context = new AppDbContext(...);
var repository = new SongRepository(context);
var service = new SongService(repository);
var controller = new SongsController(service);


| Тип | Запит №1 (два отримання) | Запит №2 (два отримання) | Кількість екземплярів |
|---|---|---|---:|
| Singleton | A, A | A, A | 1 |
| Scoped | A, A | B, B | 2 |
| Transient | A, B | C, D | 4 |


| Поняття | Питання |
|---|---|
| Authentication | Хто ти? |
| Authorization | Що тобі дозволено? | ([Microsoft Learn][1])

[1]: https://learn.microsoft.com/aspnet/core/security/authentication?utm_source=chatgpt.com "Overview of ASP.NET Core Authentication"

Наприклад, у LinkedIn Clone:
- Authentication: сервер визначив, що ти користувач із ID 25.
- Authorization: сервер перевірив, чи маєш ти право схвалювати заявки компаній.



## DI
- Singleton
`builder.Services.AddSingleton<ISongService, SongService>();`

Один екземпляр для всього життєвого циклу DI-контейнера.
Зазвичай він створюється при першому отриманні сервісу, а не безпосередньо під час реєстрації.
Використовується, наприклад, для деяких потокобезпечних кешів та спільних клієнтів зовнішніх сервісів.

При створенні запиту будуть одинакові ID навіть при новому запиті

- Scoped
`builder.Services.AddScoped<ISongService, SongService>();`

Один екземпляр на HTTP-запит, а не на виклик функції.
Якщо всередині одного запиту декілька сервісів потребують AppDbContext, вони за стандартної Scoped-реєстрації отримають один екземпляр.
Новий HTTP-запит — новий scope та новий екземпляр.

При створенні запиту будуть одинакові ID


- Transient
`builder.Services.AddTransient<ISongService, SongService>();`

Новий екземпляр при кожному окремому отриманні залежності з DI-контейнера.
Важлива деталь: виклик методу вже створеного сервісу не створює новий екземпляр.

При створенні запиту будуть різні ID


| Ситуація | Singleton | Scoped | Transient |
|---|---:|---:|---:|
| Два виклики методу одного об'єкта | 1 | 1 | 1 |
| Два отримання сервісу через DI в одному запиті | 1 | 1 | 2 |
| Два отримання через DI у різних HTTP-запитах | 1 | 2 | 2 |
**Запам'ятай: Scoped — один екземпляр на HTTP-запит, а не на виклик методу.**
##
##

5. Task та List — 🟡 Частково
Task<List<Song>> представляє операцію, результатом якої буде список пісень.

List<Song> — безпосередньо сам список.
##

## LINQ — Language Integrated Query
LINQ — це набір можливостей C#, які дозволяють декларативно працювати з даними: фільтрувати, сортувати, групувати, перетворювати та знаходити елементи.

Наприклад, маємо колекцію:
List<int> numbers = [1, 2, 3, 4, 5, 6];

Без LINQ:
`List<int> result = new();

foreach (var number in numbers)
{
    if (number % 2 == 0)
        result.Add(number);
}`

З LINQ:
`var result = numbers
    .Where(x => x % 2 == 0)
    .ToList();`

- Sorting Order
Collection
    ↓
Filtering
    ↓
TotalCount
    ↓
Sorting
    ↓
Pagination
    ↓
Mapping
    ↓
Materialization
    ↓
PagedResult


- Grouping By List Of Skills
`public List<string> GetAllSkills()
        {
            return _projects.SelectMany(x => x.Skills).Distinct().ToList();
        }`

-Статистика за категоріями — GroupBy()
`IEnumerable<Project> projects = _projects
    .GroupBy(x => x.Category)
    .Select(x => x.Project);`
`var groups = _projects.GroupBy(x => x.Category);`
`IEnumerable<IGrouping<string, Project>>`

| Кількість збігів | FirstOrDefault | SingleOrDefault |
|---:|---|---|
| 0 | Default | Default |
| 1 | Елемент | Елемент |
| 2 і більше | Перший елемент | Exception |

- Where — які елементи залишити. Select — у що їх перетворити.
##
## Async
await context.Projects
    .Where(x => x.IsActive)
    .ToListAsync();
Ми повинні чекати на відповідь БД. Асинхронність дозволяє не блокувати потік під час очікування операції введення-виведення
##

## EF Core

ORM (Object-Relational Mapping) — технологія, яка дозволяє працювати з реляційною базою даних через об'єкти мови програмування.

Як EF Core взаємодіє з PostgreSQL
HTTP Request
      ↓
Controller
      ↓
Service
      ↓
DbContext
      ↓
EF Core
      ↓
Npgsql Provider
      ↓
PostgreSQL

| Компонент | Призначення |
|---|---|
| EF Core | ORM, мапінг, відстеження змін, формування запитів |
| Npgsql EF Core Provider | Трансляція запитів для PostgreSQL |
| PostgreSQL | Зберігання та обробка даних |
Саме тому EF Core може працювати з різними СУБД за допомогою відповідних провайдерів.

DbContext — основний клас EF Core, через який програма взаємодіє з базою даних.

-Tracking
| Tracking | AsNoTracking |
|---|---|
| EF відстежує сутності | EF не відстежує сутності |
| Зручний для оновлення | Зручний для читання |
| Зміни автоматично виявляються | Зміни автоматично не зберігаються |
| Використовує Change Tracker | Не використовує його для отриманих сутностей |

-IQueryable на практиці
У попередньому уроці ти не побачив різниці між IEnumerable та IQueryable.

Тепер вона стане очевидною.
Варіант 1
```var projects = await context.Projects.ToListAsync();

var result = projects.Where(x => x.Budget >= 3000).ToList();
```
Фільтрацію виконує C#.

Варіант 2
```
IQueryable<Project> query = context.Projects;

query = query.Where(x => x.Budget >= 3000);
var result = await query.ToListAsync();
```
Фільтрацію виконує PostgreSQL.

Як побачити згенерований SQL
`Console.WriteLine(query.ToQueryString());`

# CRUD
Create — створення
`context.Projects.Add(project);
await context.SaveChangesAsync();`

Read — читання
`var project = await context.Projects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1);`

Update — оновлення
    `project.Budget = 5000;
    await context.SaveChangesAsync();`

Delete — видалення
    `context.Projects.Remove(project);
    await context.SaveChangesAsync();`

##

## Database Integration

Install-Package Npgsql.EntityFrameworkCore.PostgreSQL -Version 10.0.0
Install-Package Microsoft.EntityFrameworkCore.Design -Version 10.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.0

-Підключення PostgreSQL

`dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=SkillConnectDb;Username=postgres;Password=YOUR_PASSWORD"`

Що робить DbContext?
- Формує запити.
- Матеріалізує результати у C#-об'єкти.
- Відстежує стан сутностей.
- Зберігає зміни.
- Керує конфігурацією моделі даних.

Питання: чому не потрібно явно викликати Update()?
Тому що EF Core за замовчуванням відстежує завантажені сутності. Під час SaveChangesAsync() він виявляє їхні зміни й генерує відповідну SQL-команду
##

## Experiment 2

Як і очікувалось дані змінились там де небуло вказано AsNoTracking
Видно чіткі стани після Budget=1 Modified і після збереження Unchanged

Unchanged
Modified
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (9ms) [Parameters=[@p1='?' (DbType = Int32), @p0='?' (DbType = Decimal)], CommandType='Text', CommandTimeout='30']
      UPDATE "Projects" SET "Budget" = @p0
      WHERE "Id" = @p1;
Unchanged

WITH AS NOTRACKING
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      SELECT p."Id", p."Budget", p."Category", p."CreatedAt", p."Description", p."IsActive", p."OwnerName", p."Skills", p."Title"
      FROM "Projects" AS p
      WHERE p."Id" = @id
      LIMIT 1
Detached
Detached
Detached



-List vs context IQueryable

``IQueryable<Project> a = list.AsQueryable();
IQueryable<Project> b = context.Projects;``

| Характеристика | `a` | `b` |
|---|---|---|
| Тип | IQueryable | IQueryable |
| Джерело | List у пам'яті | PostgreSQL |
| Провайдер | LINQ to Objects | EF Core / Npgsql |
| Виконання Where | C# | SQL |
| Генерація SQL | Ні | Так |


| Властивість | Призначення |
|---|---|
| `Id` | Primary Key |
| `CompanyId` | Foreign Key |
| `Company` | Reference Navigation Property |

-Навігаційні властивості дозволяють працювати зі зв'язаними сутностями через об'єкти C#, тоді як реляційний зв'язок визначається зовнішніми ключами.

##

## IEntityTypeConfiguration
Уяви, що ти маєш 30 сутностей у DbContext.
Якщо всі зв'язки та обмеження записувати в OnModelCreating(), контекст стане величезним.

Тому створюємо окремі конфігурації.

CompanyConfiguration.cs
```public class CompanyConfiguration: IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
    }
}
```
AppDbContext.cs
```protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
```

EF Core знайде конфігурації у відповідній збірці.
*Саме цей підхід використаємо надалі в Infrastructure.*


-DeleteBehaviour
| DeleteBehavior | Результат |
|---|---|
| `Cascade` | Залежні записи також видаляються |
| `Restrict` | Видалення блокується, якщо існують залежні записи |
| `SetNull` | Foreign Key залежних записів стає `null` |

`.Include(x => x.Members).ThenInclude(x => x.Developer)`

Це називається Eager Loading — завантаження пов'язаних даних у межах початкового запиту або набору запитів.
Існують також Explicit Loading та Lazy Loading.

**Якщо ти формуєш DTO, часто достатньо Select() без Include().**

| Команда PMC | Призначення |
|---|---|
| `Add-Migration Name` | Створити міграцію |
| `Update-Database` | Застосувати міграції |
| `Get-Migration` | Переглянути список |
| `Remove-Migration` | Прибрати останню незастосовану міграцію |
| `Update-Database Init` | Повернути БД до міграції Init |

Завдання 1. Структура бази даних
`Company ─── 1:1 ─── CompanyProfile
    │
   1:N
    │
 Project ─── 1:N ─── ProjectMember ─── N:1 ─── Developer
`
##

### Створення Configurations

public class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.HasKey(x => x.Id);
        }
    }

###

## Repository

Repository дозволяє винести відповідальність за доступ до даних в окремий компонент.
Це дозволяє відокремити бізнес-логіку від деталей зберігання даних та полегшити заміну реалізації репозиторію.

-Specific Repository — репозиторій, створений для конкретної сутності або агрегату.

``` public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id);

    Task<List<Project>> GetAllAsync();

    Task<List<Project>> GetActiveAsync();

    void Add(Project project);

    void Remove(Project project);
}
```
Зверни увагу: **репозиторій не викликає SaveChangesAsync() самостійно.** Пізніше стане зрозуміло чому.

Generic Repository

Інтерфейс
```public interface IRepository<T> where T : class
{
    IQueryable<T> Query(bool tracking = false);

    Task<T?> GetByIdAsync(params object[] keyValues);

    void Add(T entity);

    void Remove(T entity);
}
```
```
public class Repository<T> : IRepository<T>
    where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Query(bool tracking = false)
    {
        return tracking ? _dbSet : _dbSet.AsNoTracking();
    }

    public async Task<T?> GetByIdAsync(params object[] keyValues)
    {
        return await _dbSet.FindAsync(keyValues);
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
}
```

Як працює Open Generic DI?
builder.Services.AddScoped(typeof(IRepository<>),typeof(Repository<>));

##

## Чи потрібен Repository поверх EF Core?
Тут важливо не зробити неправильний висновок.

Сам EF Core вже реалізує основні ідеї Repository та Unit of Work. 
Microsoft Learn

Патерн	Аналог в EF Core
Repository	DbSet<T>
Unit of Work	DbContext
Відстеження змін	ChangeTracker
Збереження змін	SaveChangesAsync
Тому створювати Generic Repository лише заради того, щоб мати більше класів, — погане архітектурне рішення.

Водночас у Clean Architecture власні репозиторії дозволяють зробити бізнес-логіку незалежною від конкретної реалізації роботи з БД. 

##
## Unit of Work
Це найважливіша нова концепція уроку.

Уяви сценарій: користувач створює проєкт та одночасно додає до нього першого розробника.

Необхідно виконати дві операції:
1. Створити Project.
2. Створити ProjectMember.
Якщо перша операція виконається, а друга завершиться помилкою, у БД може залишитися незавершений проєкт.



-[x] Друга операція завершується помилкою
Два SaveChanges
 Project збережено

 ProjectMember — помилка

Часткове збереження

Один SaveChanges
Project + ProjectMember
 Rollback обох змін

Цілісність даних збережено

За замовчуванням EF Core застосовує зміни одного виклику SaveChanges() в межах транзакції. У разі помилки ці зміни відкочуються.


-Інтерфейс Unit of Work
`public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
`
``` public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
```


Здається, що це занадто простий клас. **Але його головна цінність — відокремлення Application від конкретного EF Core API**.


_projectRepository.Add(project);
_projectMemberRepository.Add(member);
await _unitOfWork.SaveChangesAsync();

Обидва репозиторії та UnitOfWork повинні використовувати той самий екземпляр AppDbContext.

*Репозиторії лише додають, оновлюють або видаляють сутності в пам'яті (у Change Tracker від EF Core), 
а SaveChangesAsync() викликається один раз наприкінці через IUnitOfWork*

-Менше навантаження на базу. Замість кількох окремих звернень до БД під час однієї бізнес-операції, EF Core групує всі накопичені зміни та виконує їх за один прохід
-Атомарність (одна транзакція). Усі зміни (наприклад, створення поста і оновлення лічильника у користувача) відправляються в базу даних разом. Якщо хоча б один запит впаде з помилкою, база відкотить усе назад, і дані не залишаться в напівзламаному стані.

##
## Repository Pattern — чи справді він потрібен?


EF Core уже реалізовує ідеї Repository та Unit of Work. Це підтверджує навіть офіційна документація Microsoft.
Без власного Repository
Переваги:
- Менше коду.
- Повний функціонал EF Core.
- Простіше формувати складні запити.
- Менше проміжних абстракцій.
Недоліки:
- Сервіс безпосередньо залежить від EF Core.
- Складніше ізольовано тестувати бізнес-логіку.
- Можливе дублювання запитів між сервісами.
Це абсолютно нормальний підхід, зокрема в CQRS.


##

## Архітектура програмного забезпечення
найважливіше не навчитися розкидати класи по різних проєктах, а зрозуміти напрямок залежностей, відповідальність шарів та причини виникнення архітектурних проблем

Архітектура визначає:
- З яких компонентів складається система.
- За що відповідає кожен компонент.
- Як компоненти взаємодіють між собою.
- Які залежності між ними дозволені.
- Наскільки легко систему змінювати, тестувати та розширювати.


#Що таке Monolithic Architecture?
Твій поточний SkillConnect.Practice — монолітний застосунок.

Усі його функції знаходяться в одному backend-застосунку, який можна розгортати як єдине ціле.

При цьому моноліт може використовувати:
- 3-Layer Architecture;
- Clean Architecture;
- CQRS;
- DDD;
- Modular Monolith.
Тобто моноліт — не протилежність Clean Architecture. Це різні характеристики системи.



#3-Layer Architecture
3-Layer Architecture — архітектурний підхід, який розділяє застосунок на три логічні шари.

**Presentation Layer** Відповідає за взаємодію із зовнішнім світом.

У твоєму випадку це ASP.NET Core Web API

Відповідальність:
- Приймати HTTP-запити.
- Виконувати Model Binding.
- Перевіряти коректність формату вхідних даних.
- Викликати необхідний сервіс.
- Повертати HTTP Status Codes.
- Налаштовувати middleware, DI та маршрутизацію.
Приклад:

Зверни увагу, що контролер не знає:
- Як побудована таблиця Projects.
- Яку БД ми використовуємо.
- Який SQL-запит буде виконано.
- Як отриманий DTO формується із сутності.
І він не повинен цього знати.

*Це називається Separation of Concerns (SoC) — розділення відповідальності.*

**Business Logic Layer**
BLL — шар, який визначає, що повинна робити програма та за якими правилами.

Наприклад, у твоїй майбутній професійній соціальній мережі:
- Користувач не може надіслати запрошення самому собі.
- Не можна двічі надіслати однакове запрошення.
- Лише автор допису може його редагувати.
- Відгукнутися на закриту вакансію не можна.
- Видалення проєкту може залежати від його статусу та прав користувача.
-
**Data Access Layer**
DAL відповідає за отримання, збереження та представлення даних для роботи з базою.

Типовий вміст:
- Entities.
- DbContext.
- Entity configurations.
- Migrations.
- Repositories.
- Unit of Work.
- Запити до БД.
- Data Seeder.


Що таке Circular Dependency?
Уяви, що в DAL ти захотів використати ProjectDto, який знаходиться в BLL.
BLL залежить від DAL, а DAL залежить від BLL.
У випадку циклічних Project References стандартна система збирання .NET не зможе коректно зібрати таку структуру.

Виносимо DI у Layers
`using Microsoft.Extensions.DependencyInjection;`
```public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
```


`builder.Services.AddDataAccess(builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddBusinessLogic();`
Тепер саме Program.cs визначає, як поєднати всі частини застосунку.
Це місце називається **Composition Root**.
##
## Coupling та Cohesion
Coupling — зв'язаність
Показує, наскільки сильно один компонент залежить від іншого.

Cohesion — внутрішня згуртованість
Показує, наскільки логічно пов'язані обов'язки всередині одного компонента.

Наприклад, створення класу UserService, який одночасно:
- Реєструє користувачів.
- Генерує JWT.
- Надсилає електронні листи.
- Обробляє фотографії.
- Керує підписками.
- Створює дописи.
Це низька cohesion, оскільки клас має забагато різних причин для зміни.

Наша *мета — зменшувати зайву зв'язаність та підвищувати згуртованість компонентів.*

##
### Основні недоліки 3-Layer Architecture
-Найголовніший архітектурний недолік.

У твоєму коді:
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;
}

Може здатися, що бізнес-логіка не залежить від DAL, бо ми використовуємо інтерфейс.
Але де знаходиться IProjectRepository?
У DAL.
Тобто BLL повинен мати Project Reference на DAL.

Microsoft прямо виділяє *залежність бізнес-логіки від нижнього шару та його деталей реалізації як недолік традиційної Layered Architecture*.

-Як це виправляє Clean Architecture?

| 3-Layer | Clean Architecture |
| :--- | :--- |
| **BLL**<br>↓ *Залежить від*<br>**DAL**<br>`IRepository`<br>`Repository` | **Infrastructure**<br>`Repository`<br>↓ *Залежить від*<br>**Application Core**<br>`IRepository` |

```mermaid
flowchart LR
    subgraph ThreeLayer["3-Layer"]
        BLL["BLL"] -->|Залежить від| DAL["DAL<br/>IRepository<br/>Repository"]
    end

    subgraph CleanArch["Clean Architecture"]
        Infra["Infrastructure<br/>Repository"] -->|Залежить від| Core["Application Core<br/>IRepository"]
    end
```

Змінюється саме напрямок залежності вихідного коду. Infrastructure реалізує контракт, визначений внутрішнім шаром. 
Це і є ідея Dependency Inversion Principle


-Fat Services
У міру розвитку застосунку сервіс може перетворитися на величезний клас:
```UserService
├── RegisterAsync()
├── LoginAsync()
├── UpdateProfileAsync()
├── ChangePasswordAsync()
├── AddConnectionAsync()
├── AcceptConnectionAsync()
├── BlockUserAsync()
├── UploadPhotoAsync()
├── GetRecommendationsAsync()
└── ... ще 30 методів
```

3-Layer Architecture сама по собі не визначає, як декомпозувати бізнес-операції.
Виникають класи із сотнями або тисячами рядків, яких складно підтримувати.
Це одна із причин, чому розробники використовують CQRS та Vertical Slice Architecture, хоча така проблема також вирішується грамотним розділенням сервісів у звичайній 3-Layer.


-Anemic Domain Model
Поширений спосіб організації бізнес-логіки, при якому сутності є лише контейнерами даних:
```public class Project
{
    public int Id { get; set; }
    public decimal Budget { get; set; }
    public bool IsActive { get; set; }
}
```


Усі правила знаходяться в сервісах.

Але можна перенести важливе бізнес-правило безпосередньо в сутність:
```C#
public class Project
{
    public decimal Budget { get; private set; }

    public void ChangeBudget(decimal newBudget)
    {
        if (newBudget < 0)
            throw new ArgumentException("Invalid budget");

        Budget = newBudget;
    }
}
```


Тепер сутність сама контролює власний коректний стан.
Це елемент Rich Domain Model, який надалі розглянемо при вивченні DDD.
Водночас Anemic Domain Model не є автоматично поганим рішенням для простого CRUD-застосунку.

-Зміни розкидані по шарах а не за фічами

За шарами
```
Controllers/
        ├ Users
        ├ Posts
        └ Comments

        Services/
        ├ Users
        ├ Posts
        └ Comments

        Repositories/
        ├ Users
        ├ Posts
        └ Comments

За фічами
Users/
        ├ Controller
        ├ Service
        └ Data

        Posts/
        ├ Controller
        ├ Service
        └ Data

        Comments/
        ├ Controller
        ├ Service
        └ Data
```

- Надлишкова абстракція
Іноді виклик проходить такий шлях:
```Controller
    → Service
        → IRepository
            → Repository
                → DbSet
                    → Database
 ```


А сервіс при цьому не містить жодної бізнес-логіки і просто перенаправляє виклик.
Збільшення кількості шарів та абстракцій не завжди покращує архітектуру. Іноді це лише збільшує кількість коду, який потрібно підтримувати.

-Коли варто використовувати 3-Layer Architecture?

| Сценарій | Доцільність |
| :--- | :--- |
| CRUD-застосунок | Висока |
| Невеликий інтернет-магазин | Висока |
| Backend невеликої команди | Висока |
| Складна бізнес-логіка | Залежить від реалізації |
| Великий довгостроковий проєкт | Потрібна декомпозиція |
| Складна предметна область із великою кількістю правил | Розглянути альтернативи |

###