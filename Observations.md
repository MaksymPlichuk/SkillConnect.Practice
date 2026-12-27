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
## SOLID

SOLID — це п'ять принципів проєктування об'єктно-орієнтованого програмного забезпечення, спрямованих на спрощення підтримки, розширення та тестування коду.


**SOLID** — це п'ять принципів проєктування об'єктно-орієнтованого програмного забезпечення, спрямованих на спрощення підтримки, розширення та тестування коду.

* **S — Single Responsibility Principle** — Одна відповідальність
* **O — Open/Closed Principle** — Розширення без зміни стабільного коду
* **L — Liskov Substitution Principle** — Взаємозамінність реалізацій
* **I — Interface Segregation Principle** — Розділення інтерфейсів
* **D — Dependency Inversion Principle** — Інверсія залежностей


-1. S — Single Responsibility Principle
Клас повинен мати одну причину для зміни.

Не один метод, не одне поле, а **одну логічну відповідальність**.
Порушення SRP
public class UserService
{
    public void Register() { }
    public void GenerateJwt() { }
    public void SendEmail() { }
    public void ResizeAvatar() { }
    public void GeneratePdfReport() { }
}

-2. O — Open/Closed Principle
Компонент має бути відкритим для розширення, але закритим для модифікації.

-3. L — Liskov Substitution Principle
Реалізації базового типу повинні бути взаємозамінними без порушення очікуваної поведінки програми.
-4. I — Interface Segregation Principle
Клієнт не повинен залежати від методів, які йому не потрібні.
-5. D — Dependency Inversion Principle
Найважливіший принцип для розуміння Clean Architecture.
Він складається з двох ідей:
1. Високорівнева бізнес-логіка не повинна безпосередньо залежати від низькорівневих реалізацій.
2. Деталі реалізації повинні залежати від **абстракцій**, а не навпаки.

-Високорівнева бізнес-логіка (RegistrationService) не повинна залежати від низькорівневих деталей реалізації (SmtpEmailSender, база даних, зовнішні API).
-Обидва модулі мають залежати від абстракції (інтерфейсу IEmailSender), а сама абстракція має належати високорівневому шару.

А Infrastructure може реалізувати її через SMTP, зовнішній API або тестову реалізацію.

```mermaid
flowchart TD
    subgraph ThreeLayer["Традиційна 3-Layer"]
        BLL["BLL<br/>RegistrationService"] -->|Project Reference| DAL["DAL / Infrastructure<br/>IEmailSender + SmtpEmailSender"]
    end

    subgraph DI["Dependency Inversion"]
        Infra["Infrastructure<br/>SmtpEmailSender"] -->|Project Reference| App["Application<br/>IEmailSender + RegistrationService"]
    end

```
```
Проєкт: Application (немає using Infrastructure)
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}

public class RegistrationService(IEmailSender emailSender)
{
    public async Task RegisterAsync(string email)
    {
        // Логіка реєстрації...
        await emailSender.SendAsync(email, "Welcome", "...");
    }
}

// Проєкт: Infrastructure (має ProjectReference на Application)
using Application;

public class SmtpEmailSender : IEmailSender
{
    public Task SendAsync(string to, string subject, string body)
    {
        // Робота з SMTP...
        return Task.CompletedTask;
    }
}
```

-Чому взагалі існує DIP?

DIP потрібен, щоб важливі бізнес-правила не залежали від мінливих технічних деталей.

Наприклад:
Бізнес-логіка	Технічна реалізація
Створити проєкт	EF Core
Зареєструвати користувача	ASP.NET Identity
Надіслати сповіщення	SignalR
Опублікувати подію	RabbitMQ
Отримати кешовані дані	Redis
Надіслати лист	SMTP
Якщо ти заміниш RabbitMQ, Redis або PostgreSQL, правила роботи соціальної мережі не повинні через це змінитися без необхідності.

| Твоя 3-Layer | Clean Architecture |
| :--- | :--- |
| **BLL**<br>↓<br>**DAL**<br>`IRepository`<br>`Repository`<br>`Entities`<br>`DbContext`<br><br>*Бізнес-логіка залежить від шару доступу до даних.* | **Infrastructure**<br>`Repository`<br>`DbContext`<br>↓<br>**Application**<br>`IRepository`<br>`Use Cases`<br>↓<br>**Domain**<br><br>*Технічна реалізація залежить від бізнес-контрактів.* |

```mermaid
flowchart TD
    subgraph ThreeLayer["Твоя 3-Layer"]
        BLL["BLL"] --> DAL["DAL<br/>IRepository<br/>Repository<br/>Entities<br/>DbContext"]
    end

    subgraph CleanArch["Clean Architecture"]
        Infra["Infrastructure<br/>Repository<br/>DbContext"] --> App["Application<br/>IRepository<br/>Use Cases"]
        App --> Domain["Domain"]
    end
``` 

| Layer | Основне питання | Відповідальність |
| :--- | :--- | :--- |
| **Domain** | Які правила має наша система? | Entities, інваріанти, бізнес-поведінка |
| **Application** | Що система повинна виконати? | Use Cases, DTO, інтерфейси, координація |
| **Infrastructure** | Як це технічно виконати? | EF Core, PostgreSQL, Redis, RabbitMQ, зовнішні інтеграції |
| **API** | Як зовнішній світ взаємодіє із системою? | Controllers, HTTP, Middleware, Composition Root |

Наприклад, створення проєкту з учасником:
- Domain: визначає, яким може бути коректний проєкт та за яких умов дозволено додавати учасника.
- Application: отримує запит, перевіряє існування розробника через контракт репозиторію, створює сутності, координує збереження.
- Infrastructure: виконує реальні SQL-запити через EF Core.
- API: приймає POST-запит та повертає відповідний HTTP-код.

##  

## Основна ідея Clean Architecture
підхід до організації програмного забезпечення, за якого бізнес-правила знаходяться в центрі системи, а технології, що забезпечують її роботу, — зовні.
**Тобто Бізнес логіка не змінюється при зміні технологій**

Dependency Rule
Головне правило Clean Architecture:

Внутрішні шари не повинні залежати від зовнішніх.
Domain не повинен знати про Application, Infrastructure або API.

Application не повинен знати про конкретні реалізації Infrastructure.

Зовнішні шари, навпаки, можуть використовувати внутрішні.


-Domain Layer
Ядро всієї системи
Domain — це представлення предметної області (Business Domain) у коді.
Domain містить:
- Entities.
- Value Objects.
- Enums.
- Domain Events.
- Domain Services.
- Бізнес-правила та інваріанти.
- Доменні винятки.
Він не повинен залежати від ASP.NET Core, EF Core, PostgreSQL, MediatR або інших технічних деталей.

-Rich Domain Model
Anemic Domain Models — об'єктами, що зберігають дані без суттєвої бізнес-поведінки.

Зараз будь-який сервіс може виконати:
project.Budget = -5000;
Rich Domain Model - об'єкт який керує своїм станом
```public class Project
{
    public int Id { get; private set; }
    public string Title { get; private set; } = "";
    public decimal Budget { get; private set; }
    public bool IsActive { get; private set; }

    private Project() { }

    public Project(string title, decimal budget)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Invalid title");

        Title = title;
        ChangeBudget(budget);
        IsActive = true;
    }

    public void ChangeBudget(decimal budget)
    {
        if (budget < 0)
            throw new ArgumentException("Invalid budget");

        Budget = budget;
    }

    public void Close()
    {
        IsActive = false;
    }
}
```
Тепер зміна стану відбувається через визначену поведінку.
`var project = new Project("Backend API", 1500);
project.ChangeBudget(2000);`

-Що таке Інваріант — правило, яке повинно зберігатися протягом існування коректної сутності.

-Value Objects
На відміну від Entity, Value Object визначається своїм значенням, а не ID.
Entity	Value Object
User	Email
Project	Money
Message	DateRange
Job	Address
Наприклад, два об'єкти Money з однаковою сумою та валютою можуть вважатися рівними за значенням.
`public record Money(decimal Amount, string Currency);`

-Application Layer
Координатор бізнес-операцій
Якщо Domain визначає правила системи, то Application визначає, які операції може виконувати користувач або інша система.
Такі операції називають Use Cases.

Наприклад:
- RegisterUser.
- CreatePost.
- SendConnectionRequest.
- AcceptConnectionRequest.
- CreateProjectWithMember.
- GetProjectDetails.
Application зазвичай містить:
- Use Cases або Application Services.
- Interfaces.
- DTOs.
- Валідацію вхідних даних.
- Mapping.
- Координацію транзакцій.
- Commands та Queries після впровадження CQRS.

-Domain Logic vs Application Logic

Це принципово різні речі.

| Domain Logic | Application Logic |
| :--- | :--- |
| Бюджет не може бути від'ємним | Отримати проєкт із репозиторію |
| Закритий проєкт не приймає учасників | Знайти розробника за ID |
| Запрошення не можна прийняти двічі | Викликати метод Accept() |
| Правила зміни статусу | Зберегти зміни |
| Контроль коректного стану | Перетворити результат на DTO |

``` public async Task<bool> ChangeBudgetAsync(int projectId, decimal newBudget)
{
    var project = await _repository.GetByIdAsync(projectId);

    if (project == null)
        return false;

    project.ChangeBudget(newBudget);

    await _unitOfWork.SaveChangesAsync();

    return true;
}
```
*Application не вирішує, який бюджет допустимий. Він доручає це Domain.
При цьому Domain нічого не знає про отримання сутності з репозиторію або збереження в PostgreSQL.*

Куди потрапляють Repository Interfaces - у Application
Тепер визначимо контракт :
```public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id);

    void Add(Project project);

    void Remove(Project project);
}
```

У цьому контракті немає:
- DbSet;
- DbContext;
Application визначає, що йому потрібно отримати, але не визначає, як реалізація отримає ці дані.
У деяких реалізаціях Clean Architecture або DDD контракти репозиторіїв розміщують у Domain.

-Infrastructure Layer
Реалізація технічних деталей
Infrastructure реалізує контракти внутрішніх шарів.

Типові компоненти:
- EF Core та DbContext.
- Fluent API configurations.
- Migrations.
- Реалізації Repository.
- Реалізація Unit of Work.
- Redis.
- RabbitMQ.
- Поштові сервіси.
- Інтеграція з файловими сховищами.
- Реалізація автентифікаційних механізмів.


-Presentation Layer (API)
Точка входу в систему
Цей шар **практично не змінився порівняно з 3-Layer.**

Він містить:
- Controllers.
- Middleware.
- HTTP Requests та Responses.
- Authentication та Authorization configuration.
- Swagger/OpenAPI.
- Composition Root.
- HTTP-specific DTO за необхідності.
Контролер повинен отримати запит, викликати Use Case і перетворити результат на HTTP-відповідь.

# Project References

```mermaid
flowchart TD
    API["API"]
    Infra["Infrastructure"]
    App["Application"]
    Domain["Domain"]

    API -.->|DI wiring| Infra
    API --> App
    Infra --> App
    Infra --- Domain
    App --> Domain
```

-Ось навіщо потрібен DIP: він дозволяє змінювати реалізації та тестувати бізнес-логіку незалежно від конкретної інфраструктури.
| **ConnectionService**<br>Application | |
| :---: | :---: |
| ↓ | |
| **INotificationPublisher**  | **INotificationPublisher** |
| ↑ | ↑ |
| **RabbitMqNotificationPublisher**<br>Production | **InMemoryNotificationPublisher**<br>Unit Test |
##
## Структура на Clean Architecture
```
SkillConnect.sln
│
├── SkillConnect.Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── ValueObjects/
│   └── Exceptions/
│
├── SkillConnect.Application/
│   ├── Interfaces/
│   ├── DTOs/
│   ├── Services/
│   └── DependencyInjection.cs
│
├── SkillConnect.Infrastructure/
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/
│   │   └── Migrations/
│   ├── Repositories/
│   ├── Queries/
│   └── DependencyInjection.cs
│
└── SkillConnect.API/
    ├── Controllers/
    ├── Middleware/
    ├── Program.cs
    └── appsettings.json
```
-Project Reference
| Проєкт | Залежить від |
| :--- | :--- |
| **Domain** | Жодного іншого шару |
| **Application** | Domain |
| **Infrastructure** | Application, Domain |
| **API** | Application, Infrastructure |


-Недоліки Clean Architecture
| Недолік | Наслідок |
| :--- | :--- |
| Більше абстракцій | Більше інтерфейсів і реалізацій |
| Складніша структура | Вищий поріг входження для команди |
| Mapping | Додаткове перетворення даних |
| Складніші контракти | Потрібно заздалегідь розуміти потреби Use Cases |
| Надмірне застосування | Boilerplate та штучне дроблення простого коду |

*Clean Architecture виправдана, коли користь від незалежності бізнес-логіки, тестованості та розвитку функціоналу перевищує вартість додаткової складності.

##
## Fix після переходу на Clean Architecture

Application services не мають Include SelectMany - це EF методи
тому можна
-A Створити інтерфейс репозиторію та сам репозиторій у Infrastructre
-B Створити інтерфейс IQuery та сам Query (який як репозиторій використовуватиме _context) у Infrastructre
##

## Rich Model +-
Rich Domain Model спрощує сервіси (або CQRS Command Handlers) і прибирає дублювання бізнес-правил.
Для повного перетворення на Rich Model треба додати конструктор + зробити set private

Що реально стає простішим
-Немає розмазаної валідації по різних сервісах.
Замість того, щоб у 3 різних місцях `(наприклад, ProjectService, AdminService, UpdateProjectHandler)` перевіряти:

```if (!project.IsActive) throw ...;
if (dto.Budget < 0) throw ...;
project.Budget = dto.Budget;
ти пишеш один рядок:

project.ChangeBudget(dto.Budget);
```
-Неможливо випадково зламати стан об'єкта.
Через private set і IReadOnlyCollection компілятор просто не дасть іншому розробнику (або тобі через місяць) написати project.Budget = -100 чи project.Members.Add(...) в обхід перевірки на дублікати.

-Легше читати бізнес-сценарії.
Хендлер або сервіс перетворюється на коротку інструкцію: дістав → викликав метод → зберіг:

```var project = await _repository.GetByIdWithMembersAsync(id);
project.AddMember(developerId, role);
await _unitOfWork.SaveChangesAsync();
```
Простіші юніт-тести.
Щоб протестувати правило «не можна додати розробника в закритий проєкт», тобі більше не треба мокати репозиторій чи AppDbContext — достатньо створити new Project(...), викликати .Close() і перевірити, що .AddMember(...) кидає виняток.

-Чесний мінус
Загальний обсяг коду на старті навіть трохи зростає: сам клас Project стає довшим, з'являються приватні конструктори, backing-поля (_members) і додаткові налаштування в EF Core (UsePropertyAccessMode).

**Тому для простого CRUD Rich-модель часто зайва.** Вона починає реально економити час і нерви тоді, коли в проєкті з'являються нетривіальні правила (статуси, обмеження, ліміти, переходи між станами), які не можна довіряти пам'яті розробника.

-До CQRS
| Критерій | Repository | Queries |
| :--- | :--- | :--- |
| **Основне призначення** | Робота з доменними об'єктами | Отримання даних для користувача |
| **Повертає** | Зазвичай Entity | Зазвичай DTO |
| **Change Tracking** | За потреби | Зазвичай AsNoTracking |
| **Змінює стан** | Може | Ні |
| **Типові методи** | Add, Remove, FindAsync | Select, GroupBy, Pagination |
| **Реалізація** | Infrastructure | Infrastructure |
| **Контракт** | Application | Application |

-Чому GetProjectDetailsAsync не порушує Clean Architecture?
Тут ти плутаєш бізнес-логіку та логіку отримання даних.
Твій вкладений Select, який формує ProjectDetailsDto, не встановлює бізнес-правила. Він лише визначає, які дані потрібно отримати та в якому вигляді їх повернути.

-Application Usecases
Ситуація #2 GET із бізнес-правилами
Уяви, що проєкт приватний і його можуть переглядати лише учасники.

Тоді Application координуватиме:
```public async Task<ProjectDetailsDto?> GetDetailsAsync(
    int projectId, int developerId)
{
    var member = await _memberRepository
        .GetByIdAsync(projectId, developerId);

    if (member == null)
        return null;

    return await _queries.GetByIdAsync(projectId);
}
```

Тут Application уже приймає рішення, чи дозволено виконувати операцію.

Ситуація #3. Зміна даних
```public async Task<bool> CloseProjectAsync(int id)
{
    var project = await _repository.GetByIdAsync(id);

    if (project == null)
        return false;

    project.Close();

    await _unitOfWork.SaveChangesAsync();

    return true;
}
```

Тут Application:
1. Отримує сутність через Repository.
2. Викликає поведінку Domain.
3. Координує збереження через Unit of Work.

##
## CQRS
Command Query Responsibility Segregation — патерн, який розділяє відповідальність за читання та зміну стану системи.
```mermaid
flowchart LR
    subgraph Command["Command — Змінює стан системи"]
        direction TB
        C1["CreateProject"]
        C2["UpdateProject"]
        C3["DeleteProject"]
        C4["AddMember"]
        C5["CloseProject"]
    end

    subgraph Query["Query — Отримує інформацію без зміни бізнес-стану"]
        direction TB
        Q1["GetProjects"]
        Q2["GetProjectDetails"]
        Q3["GetStatistics"]
        Q4["GetSkills"]
        Q5["GetProjectMembers"]
    end
```

Раніше ти створював один великий `ProjectService`, який виконував усі операції.

```mermaid
flowchart TD
    subgraph Before["До CQRS"]
        direction TB
        C_Before["ProjectsController"] --> PS["ProjectService"]
        subgraph PS_Methods["ProjectService"]
            direction LR
            M1["GetAllAsync"]
            M2["CreateAsync"]
            M3["GetByIdAsync"]
            M4["UpdateAsync"]
            M5["GetStatisticsAsync"]
            M6["DeleteAsync"]
            M7["GetDetailsAsync"]
            M8["AddMemberAsync"]
        end
    end

    subgraph After["Після CQRS"]
        direction TB
        C_After["ProjectsController"] --> Med["MediatR"]
        Med --> Q1["GetProjectsHandler<br/>(Query)"]
        Med --> Cmd1["CreateProjectHandler<br/>(Command)"]
        Med --> Q2["GetDetailsHandler<br/>(Query)"]
        Med --> Cmd2["UpdateProjectHandler<br/>(Command)"]
    end
```

Проте не плутай CQRS із простим розділенням великого сервісу на маленькі класи. **Основна ідея CQRS — незалежне моделювання читання та запису даних.**


- Навіщо розділяти читання та запис?
Головна причина на практиці — архітектурна чистота
Припустимо, користувач відкриває свій профіль у соціальній мережі.

Йому потрібно отримати:
- Ім'я.
- Досвід роботи.
- Освіту.
- Навички.
- Кількість підписників.
- Інформацію про зв'язок з іншим користувачем.
Це можуть бути дані з десяти таблиць, але користувачу не потрібні цілі доменні сутності з їхньою поведінкою. Йому потрібна оптимізована проєкція:
```
public class UserProfileDto
{
    public string FullName { get; set; } = "";
    public int FollowersCount { get; set; }
    public bool IsConnected { get; set; }
}
```
А при прийнятті запрошення зовсім інша ситуація: потрібно завантажити відповідну сутність, перевірити її стан, викликати бізнес-метод і зберегти зміни.
Саме тому вимоги до читання та запису відрізняються.

- Read Model vs Write Model
| Характеристика | Read Model | Write Model |
| :--- | :--- | :--- |
| **Основна мета** | Швидко отримати потрібні дані | Коректно змінити стан |
| **Представлення** | DTO, проєкції | Domain Entities |
| **Tracking** | Зазвичай вимкнено | Часто необхідний |
| **Бізнес-інваріанти** | Не змінює стан | Забезпечує коректність змін |
| **Типовий результат** | Дані для клієнта | Результат операції, ID |


- Чи потрібні дві бази даних для CQRS?
Ні. Є різні рівні реалізації цього патерну.
```mermaid
flowchart LR
    subgraph Simple["Спрощений CQRS (Наш варіант)"]
        direction TB
        subgraph S_Ops[" "]
            direction LR
            S_Write["Write"]
            S_Read["Read"]
        end
        S_DB[("PostgreSQL")]
        S_Write --> S_DB
        S_Read --> S_DB
    end

    subgraph Extended["Розширений CQRS"]
        direction TB
        subgraph E_Ops[" "]
            direction LR
            E_Write["Write"]
            E_Read["Read"]
        end
        E_WriteDB[("Write DB")]
        E_ReadDB[("Read DB")]
        E_Sync["Синхронізація через події"]

        E_Write --> E_WriteDB
        E_Read --> E_ReadDB
        E_WriteDB -.-> E_Sync
        E_Sync -.-> E_ReadDB
    end
```
Microsoft виділяє обидва варіанти: окремі моделі можуть використовувати спільну БД або різні сховища.
##
### Що таке MediatR
MediatR — бібліотека для реалізації патерну Mediator у .NET.
Вона дозволяє відправити запит відповідному Handler без необхідності напряму викликати цей клас.

Без MediatR
```public ProjectsController( IProjectService projectService,
    IProjectMemberService memberService,
    IProjectStatisticsService statisticsService)
{
    // ...
}
```
З MediatR
``public ProjectsController(ISender sender)
{
    _sender = sender;
}``

Конкретна операція визначається типом переданого запиту.
`await _sender.Send(new GetProjectDetailsQuery(id));`
MediatR знаходить відповідний Handler через DI Container та викликає його.
    
| Інтерфейс | Призначення |
| :--- | :--- |
| `IRequest<TResponse>` | Опис запиту та типу результату |
| `IRequestHandler<TRequest,TResponse>` | Реалізація запиту |
| `ISender` | Відправлення запиту одному Handler |
| `IPublisher` | Публікація сповіщення для відповідних Handler |
| `IMediator` | Об'єднує `ISender` та `IPublisher` |
| `IPipelineBehavior` | Обробка запиту до та після Handler |


Реєстрація у Application -> DependencyInjection.cs
```services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(DependencyInjection).Assembly));
```
Що тут відбувається?
- typeof(DependencyInjection).Assembly визначає збірку Application.
- MediatR знаходить у ній реалізації Handler.
- Реєструє їх та необхідні інтерфейси в DI Container.
Тобі не потрібно окремо реєструвати кожен Handler через AddScoped.


Створюємо перший Query
=
Крок 1. Request
`Application/Features/Projects/Queries/GetProjectDetails/GetProjectDetailsQuery.cs`
```
using MediatR;
public record GetProjectDetailsQuery(int Id) 
        : IRequest<List<ProjectDetailsDto>>;
```

record - reference тип щось як class тільки immutable

Цей об'єкт описує:
- Яку операцію потрібно виконати.
- Які вхідні дані вона приймає.
- Який результат повинна повернути.
У цьому випадку Id — вхідні дані, а List<ProjectDetailsDto> — результат.


Крок 2. Handler
GetProjectDetailsQueryHandler.cs

```csharp
public class GetProjectDetailsQueryHandler
    : IRequestHandler<GetProjectDetailsQuery, List<ProjectDetailsDto>>
{
    private readonly IProjectQueries _queries;

    public GetProjectDetailsQueryHandler(IProjectQueries queries)
    {
        _queries = queries;
    }

    public async Task<List<ProjectDetailsDto>> Handle(
        GetProjectDetailsQuery request,
        CancellationToken cancellationToken)
    {
        return await _queries.GetProjectDetailsAsync(request.Id);
    }
}
```
Крок 3. Controller
```csharp
private readonly ISender _sender;

public ProjectsController(ISender sender)
{
    _sender = sender;
}


[HttpGet("{id}/details")]
public async Task<IActionResult> GetDetailsById(int id, CancellationToken cancellationToken)
{
    var result = await _sender.Send(new GetProjectDetailsQuery(id), cancellationToken);
    return Ok(result);
}
```


Створюємо перший Command
=

1. Command
`public record CloseProjectCommand(int ProjectId): IRequest<bool>;`
2. Command Handler
```
public class CloseProjectCommandHandler
    : IRequestHandler<CloseProjectCommand, bool>
{
    private readonly IProjectRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CloseProjectCommandHandler(IProjectRepository repository,IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        CloseProjectCommand request,
        CancellationToken cancellationToken)
    {
        var project = await _repository.GetByIdAsync(request.ProjectId);

        if (project == null)
            return false;

        project.Close();
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
```
3. Controller
```
[HttpPatch("{id}/close")]
public async Task<IActionResult> Close(int id, CancellationToken cancellationToken)
{
    var result = await _sender.Send(new CloseProjectCommand(id), cancellationToken);

    if (!result)
        return NotFound();

    return NoContent();
}
```

- Send vs Publish
```mermaid
flowchart LR
    subgraph Send["Send — Один запит — один відповідний Handler"]
        direction TB
        Req["IRequest"] --> ReqH["IRequestHandler"] --> Res["Result"]
    end

    subgraph Publish["Publish — Одне сповіщення — декілька незалежних Handler"]
        direction TB
        Notif["INotification"] --> H1["EmailHandler"]
        Notif --> H2["LogHandler"]
        Notif --> H3["NotificationHandler"]
    end
```
Pipeline Behavior - дозволяє виконувати спільну логіку до та після виклику Handler.

Згодом FluentValidation буде перевіряти вхідні дані через Pipeline Behavior.
А інваріанти Domain при цьому залишаться в самих сутностях. Це різні рівні перевірки.


```
SkillConnect.Application/
│
├── Interfaces/
│   ├── IProjectRepository.cs
│   ├── IProjectQueries.cs
│   └── IUnitOfWork.cs
│
├── Features/
│   ├── Projects/
│   │   ├── Commands/
│   │   │   ├── CreateProject/
│   │   │   │   ├── CreateProjectCommand.cs
│   │   │   │   └── CreateProjectCommandHandler.cs
│   │   │   └── CloseProject/
│   │   │       ├── CloseProjectCommand.cs
│   │   │       └── CloseProjectCommandHandler.cs
│   │   │
│   │   └── Queries/
│   │       ├── GetProjects/
│   │       └── GetProjectDetails/
│   │           ├── GetProjectDetailsQuery.cs
│   │           └── GetProjectDetailsQueryHandler.cs
│   │
│   └── ProjectMembers/
│       ├── Commands/
│       └── Queries/
│
├── DTOs/
└── DependencyInjection.cs
```

- Чи потрібно видаляти Services?
Не всі.

Якщо тобі потрібен ProjectService лише як проміжна ланка:
Controller
    → MediatR
        → Handler
            → ProjectService
                → Repository


А **Handler нічого не робить, окрім виклику ProjectService**, ти, ймовірно, створив зайву абстракцію.

У такому випадку краще:
Controller
    → MediatR
        → Handler
            → Repository


Але спільні сервіси з корисною відповідальністю можуть залишатися:
- ITokenService.
- IEmailSender.
- ICurrentUserService.
- Спільна бізнес-політика.
- Сервіс, який використовується кількома Use Cases.
CQRS не забороняє Services. Він допомагає організувати бізнес-сценарії.

- Переваги та недоліки CQRS і MediatR
| Переваги | Недоліки |
| :--- | :--- |
| Чіткий поділ читання та запису | Більше файлів |
| Ізольовані бізнес-сценарії | Додаткові абстракції |
| Простіше тестувати окремі Handler | Менш очевидний шлях виклику |
| Оптимізація read-моделі | Необов'язкова складність для CRUD |
| Спільні Pipeline Behaviors | Витрати на підтримку |


Непотрібно Task в IRequest<...>  MediatR сам обгортає тип відповіді у Task у методі Handle.

Неправильно: `public record GetProjectsQuery(ProjectFilterDto filter) : IRequest<Task<PagedResult<ProjectDto>>>`
Правильно:
```
public record GetProjectsQuery(ProjectFilterDto Filter) : IRequest<PagedResult<ProjectDto>>;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, PagedResult<ProjectDto>>
{
    private readonly IProjectQueries _queries;

    public GetProjectsQueryHandler(IProjectQueries queries)
    {
        _queries = queries;
    }

    public Task<PagedResult<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        return _queries.GetAllAsync(request.Filter);
    }
}
```
###
## Pipline Behaviour 
Це одна з найважливіших переваг MediatR, яку ми використаємо вже на наступному уроці.
Pipeline Behavior дозволяє виконувати спільну логіку до та після виклику Handler.
```mermaid
flowchart TD
    Controller["Controller"] --> Logging["Logging Behavior"]

    subgraph Pipeline["MediatR Pipeline"]
        direction TB
        Logging --> Validation["Validation Behavior"]
        Validation --> Handler["Command / Query Handler"]
    end

    Handler --> Response["Response"]
```

Таким чином, нам не потрібно вручну писати в кожному Handler валідацію
Згодом FluentValidation буде перевіряти вхідні дані через Pipeline Behavior.
А інваріанти Domain при цьому залишаться в самих сутностях. Це різні рівні перевірки.

##
## Заміна Repostory на IAppDbContext +-
Створення репозиторіїв у деяких Handler забирає всю логіку і робить їх простими надлишкомими шарами
```
public class GetProjectDetailsQueryHandler : IRequestHandler<GetProjectDetailsQuery, List<ProjectDetailsDto>>
{
    private readonly IProjectQueries _queries;
    public GetProjectDetailsQueryHandler(IProjectQueries queries)
    {
        _queries = queries;
    }
    public async Task<List<ProjectDetailsDto>> Handle(GetProjectDetailsQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetProjectDetailsAsync(request.Id); //Зайва абстракція Infrastructure Queries
    }
}
```
тому можна замінити їх на IAppDbContext
```mermaid
flowchart
    subgraph Current["Поточна реалізація"]
        direction TB
        C1["Controller"] --> M1["MediatR"]
        M1 --> H1["Handler"]
        H1 --> I1["IRepository / IProjectQueries"]
        I1 --> R1["Repository / Queries"]
        R1 --> DB1["DbContext"]
    end

    subgraph Compromise["IAppDbContext"]
        direction TB
        C2["Controller"] --> M2["MediatR"]
        M2 --> H2["Handler"]
        H2 --> I2["IAppDbContext"]
        I2 --> DB2["AppDbContext"]
    end
```
| Критерій | Repository | IAppDbContext |
| :--- | :--- | :--- |
| **Кількість коду** | Більша | Менша |
| **Гнучкість LINQ** | Залежить від контракту | Висока |
| **Незалежність від EF Core** | Можлива | Низька |
| **Ізольоване тестування** | Простіше | Складніше |
| **Контроль Project References** | Так | Так |
| **Швидкість розробки** | Залежить від реалізації | Часто вища |

```
public interface IAppDbContext
{
    DbSet<Project> Projects { get; }
    DbSet<ProjectMember> ProjectMembers { get; }
    DbSet<Developer> Developers { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
```
Реєстрація в Infrastructure:
```
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

services.AddScoped<IAppDbContext>(sp =>
    sp.GetRequiredService<AppDbContext>());
```
Але пам'ятай про компроміс: через DbSet твій Application матиме залежність від EF Core. 
Це не руйнує всю Clean Architecture, проте зменшує її технологічну незалежність

##
## FluentValidation
- Яку проблему він вирішує?
Зараз у твоєму ProjectsController є такий код:
```
if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
{
    return BadRequest("Invalid pagination parameters");
}
```

Тепер уяви, що в дипломній роботі буде 60 Commands та Queries.
Кожен із них потенційно потребуватиме перевірок довжини рядків, ідентифікаторів, email, паролів, дат, параметрів пагінації тощо.

Якщо робити це вручну, отримаємо дублювання коду та різні формати помилок.
FluentValidation — бібліотека для декларативного опису правил валідації об'єктів.
Замість численних if ти описуєш правила для конкретного типу об'єкта в окремому Validator.

```mermaid
flowchart LR
    API["<b>API — Model Validation</b><br/>Чи можна перетворити HTTP-запит на об'єкт C#? Чи коректний JSON і типи параметрів?"]
    APP["<b>Application — FluentValidation</b><br/>Чи відповідає Command або Query вимогам до вхідних даних?"]
    DOM["<b>Domain — Business Invariants</b><br/>Чи дозволена операція відповідно до бізнес-правил і поточного стану сутності?"]
    DB["<b>Database — Constraints</b><br/>Чи зберігається цілісність даних: FK, UNIQUE, NOT NULL, CHECK?"]

    API --> APP --> DOM --> DB
```
FluentValidation не замінює Domain Invariants.
Не видаляй із Project перевірку від'ємного бюджету лише тому, що додав аналогічну перевірку у Validator. Сутність може використовуватися не тільки через MediatR.

Пакет встановлюємо в SkillConnect.Application
```
Install-Package FluentValidation -Version 11.11.0 -ProjectName SkillConnect.Application
Install-Package FluentValidation.DependencyInjectionExtensions -Version 11.11.0 -ProjectName SkillConnect.Application
```
Усі правила починаються з RuleFor()
`RuleFor(x => x.Title).NotEmpty().MaximumLength(200);`


Практичний приклад: GetProjectsQueryValidator

`public record GetProjectsQuery(ProjectFilterDto Filter): IRequest<PagedResult<ProjectDto>>;`

Створимо Validator для самого `ProjectFilterDto` поруч із **DTO або у відповідній Feature**:
```
using FluentValidation;
using SkillConnect.Practice.Dtos;

public class ProjectFilterValidator
    : AbstractValidator<ProjectFilterDto>
{
    public ProjectFilterValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.MinBudget)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinBudget.HasValue);

        RuleFor(x => x.MaxBudget)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxBudget.HasValue);

        RuleFor(x => x.MaxBudget)
            .GreaterThanOrEqualTo(x => x.MinBudget)
            .When(x => x.MinBudget.HasValue &&
                       x.MaxBudget.HasValue);

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .Must(value => new[]
            {
                "id", "budget", "title", "createdAt"
            }.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sorting field.");
    }
}
```
```
Далі створюємо GetProjectsQueryValidator:
using FluentValidation;

public class GetProjectsQueryValidator
    : AbstractValidator<GetProjectsQuery>
{
    public GetProjectsQueryValidator()
    {
        RuleFor(x => x.Filter)
            .NotNull()
            .SetValidator(new ProjectFilterValidator());
    }
}
```
Навіщо два Validators?
Ти отримуєш можливість повторно використовувати ProjectFilterValidator, якщо такий DTO буде застосований у декількох запитах.
SetValidator() запускає перевірку вкладеного об'єкта. Якщо вкладений об'єкт дорівнює null, сам вкладений Validator не запуститься, тому додали NotNull()
```
var validator = new GetProjectsQueryValidator();
var result = await validator.ValidateAsync(query);
```
Результатом буде ValidationResult, який містить:
- IsValid — чи пройшли всі правила;
- Errors — колекцію помилок;
- PropertyName — поле, в якому виникла помилка;
- ErrorMessage — повідомлення;
- ErrorCode — код помилки.
##
## Pipline Behaviour 
Pipeline Behavior — механізм виконання додаткової логіки до та після Handler.
За принципом роботи він нагадує Middleware, але працює на рівні MediatR, а не всього HTTP-запиту.

| Критерій | Middleware | Pipeline Behavior |
| :--- | :--- | :--- |
| **Рівень** | ASP.NET Core | MediatR |
| **Отримує** | `HttpContext` | Command або Query |
| **Працює без HTTP** | Ні | Так |
| **Типове застосування** | CORS, HTTP logging, exceptions | Validation, logging, caching, transactions |
| **Шар** | API | Application |

Наприклад, якщо в майбутньому ти викличеш Command із RabbitMQ Consumer через ISender.Send(), він також пройде через ValidationBehavior, хоча HTTP-запиту взагалі не було.
Це одна з головних переваг валідації в Application.

Як працює IPipelineBehavior?
`public interface IPipelineBehavior<TRequest, TResponse>`
- TRequest — Command або Query;
- TResponse — тип результату Handler.

```
public async Task<TResponse> Handle(
    TRequest request,
    RequestHandlerDelegate<TResponse> next,
    CancellationToken cancellationToken)
{
    // Логіка до Handler

    var response = await next();

    // Логіка після Handler

    return response;
}
```

next() — делегат, який запускає наступний Behavior або сам Handler, якщо наступних Behaviors вже немає.
Якщо не викликати next(), подальше виконання Pipeline припиниться.
Це називають **short-circuiting.**

- Реалізація ValidationBehavior
```
SkillConnect.Application/
└── Common/
    └── Behaviors/
        └── ValidationBehavior.cs
```
```
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace SkillConnect.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(
        IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var failures = new List<ValidationFailure>();

        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);

            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        return await next();
    }
}
```
Application/DependencyInjection.cs
```
services.AddValidatorsFromAssembly(
    typeof(DependencyInjection).Assembly);

services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(DependencyInjection).Assembly);

    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
```

AddOpenBehavior() означає, що DI може створювати різні конкретні реалізації одного Generic Behavior, наприклад:
(Знаходяться у Feature)
`ValidationBehavior<GetProjectsQuery, PagedResult<ProjectDto>>`
`ValidationBehavior<CloseProjectCommand, bool>`
Не потрібно реєструвати кожну реалізацію окремо. Цей механізм підтримує і твоя встановлена версія MediatR

Різні Behaviors крім валідації ще Логування
```
cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
```
##
## Result Pattern?
Це патерн, за яким метод повертає об'єкт, що явно представляє успіх або очікувану невдачу операції.

-Реалізація власного Result
ErrorType.cs
```
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Forbidden
}
```
Error.cs
```
public sealed record Error(
    string Code,
    string Message,
    ErrorType Type);
```
Чому саме `record`? Помилка є значенням, яке описують її властивості. Нам не потрібна окрема ідентичність об'єкта помилки.
Result.cs
```
public sealed class Result<T> where T : notnull
{
    private readonly T? _value;

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error? Error { get; }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            "Cannot access the value of a failed result.");

    private Result(T? value, Error? error)
    {
        _value = value;
        Error = error;
        IsSuccess = error is null;
    }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(value, null);
    }

    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<T>(default, error);
    }
}
```
```
SkillConnect.Application/
└── Common/
    └── Results/
        ├── Result.cs
        ├── Error.cs
        └── ErrorType.cs
```
Application не повинен повертати IActionResult, BadRequest() чи NotFound(). Це деталі HTTP.
```
using Microsoft.AspNetCore.Mvc;
using SkillConnect.Application.Common.Results;

public static class ErrorMapper
{
    public static IActionResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => 400,
            ErrorType.NotFound => 404,
            ErrorType.Conflict => 409,
            ErrorType.Forbidden => 403,
            _ => 500
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Type.ToString(),
            Detail = error.Message
        };

        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}
```
Зараз наш ValidationBehavior кидає ValidationException.
Але якщо нічого більше не налаштувати, API не знатиме, що це помилка вхідних даних, і може повернути 500.
У .NET можна використати IExceptionHandler.

ValidationExceptionHandler.cs
```
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
            return false;

        var errors = validationException.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(x => x.ErrorMessage)
                    .Distinct()
                    .ToArray());

        await Results.ValidationProblem(errors)
            .ExecuteAsync(httpContext);

        return true;
    }
}
```
Реєстрація в Program.cs До builder.Build():
```
builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    ValidationExceptionHandler>();
```
Після builder.Build(), до інших middleware та MapControllers(): `app.UseExceptionHandler();`

##
## ASP Identity JWT

```
SkillConnect.Application/
├── Common/
│   └── Results/
├── Interfaces/
│   ├── IIdentityService.cs
│   ├── ITokenService.cs
│   └── ICurrentUserService.cs
└── Features/
    └── Auth/
        ├── Commands/
        │   ├── Register/
        │   ├── Login/
        │   ├── RefreshToken/
        │   └── Logout/
        └── Queries/
            └── GetCurrentUser/

SkillConnect.Infrastructure/
├── Identity/
│   ├── AppUser.cs
│   └── IdentityService.cs
├── Services/
│   └── JwtTokenService.cs
└── Persistance/
    └── Configurations/
        └── RefreshTokenConfiguration.cs

SkillConnect.API/
└── Controllers/
    └── AuthController.cs
```
ASP.NET Core Identity — готова система керування обліковими записами користувачів.
Вона бере на себе:
- хешування паролів;
- створення користувачів;
- перевірку паролів;
- management ролей;
- підтвердження email;
- відновлення пароля;
- блокування після невдалих спроб входу;
- зберігання claims та зовнішніх логінів.

| Пакет | Проєкт |
| :--- | :--- |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | Infrastructure |
| Microsoft.AspNetCore.Authentication.JwtBearer | API |
| System.IdentityModel.Tokens.Jwt | Infrastructure |

У Infrastructure створи Identity/AppUser.cs:
using Microsoft.AspNetCore.Identity;
`public class AppUser : IdentityUser<int> {}`

Зміна AppDbContext

`public class AppDbContext: IdentityDbContext<AppUser, IdentityRole<int>, int>, IAppDbContext {}`

Infrastructure/DependencyInjection
Налаштовуємо вимоги для користувача
```
services.AddIdentityCore<AppUser>(opt =>
{
   ...
})
.AddRoles<IdentityRole<int>>()
.AddSignInManager()
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

services.AddScoped<IIdentityService, IdentityService>();
```


<ItemGroup>
	<FrameworkReference Include="Microsoft.AspNetCore.App" />	//для AddSignInManager
</ItemGroup>



```mermaid
flowchart TD
    subgraph API["API"]
        direction TB
        AuthCtrl["AuthController"]
    end

    subgraph Application["Application"]
        direction TB
        Handlers["RegisterCommandHandler · LoginCommandHandler"]
        IIdentity["IIdentityService"]
        IToken["ITokenService"]
    end

    subgraph Infrastructure["Infrastructure"]
        direction TB
        IdentitySvc["IdentityService<br/>(UserManager, SignInManager)"]
        JwtSvc["JwtTokenService<br/>(Генерація та підпис JWT)"]
    end

    subgraph Domain["Domain"]
        direction TB
        DomainRules["Сутності профілю, бізнес-правила"]
    end

    API --> Application
    Infrastructure -.-> Application
    Infrastructure --> IdentitySvc
    Infrastructure --> JwtSvc
    Application -.-> Domain
```
У Application можна визначити контракт:
```
public record IdentityAccount(
    int Id,
    string Email,
    IList<string> Roles);


public interface IIdentityService
{
    Task<Result<IdentityAccount>> RegisterAsync(
        string email,
        string password);

    Task<Result<IdentityAccount>> VerifyCredentialsAsync(
        string email,
        string password);
}
```
##
## JWT 
Налаштування
```
{
  "Jwt": {
    "Issuer": "SkillConnect",
    "Audience": "SkillConnectClient",
    "AccessTokenMinutes": 30,
    "RefreshTokenDays": 7
  }
}
```
Інтерфейс в Application
```
public interface ITokenService
{
    string GenerateAccessToken(IdentityAccount account);
}
```
Реалізація в Infrastructure
```
public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateAccessToken(IdentityAccount account)
    {
        var jwt = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(jwt["Key"]!));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,
                account.Id.ToString()),

            new(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        foreach (var role in account.Roles)
        {
            claims.Add(new Claim("role", role));
        }

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
```
Перевірка JWT в API
```
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(
                        builder.Configuration["Jwt:Key"]!)),

                ValidAlgorithms =
                    new[] { SecurityAlgorithms.HmacSha256 },

                RoleClaimType = "role",
                NameClaimType = "sub",

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });
```
Захист API та поточний користувач
```
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
```
Спочатку сервер визначає, хто зробив запит. Потім перевіряє його права.
Як отримати ID користувача?
Для API можна отримати: `var userId = User.FindFirst("sub")?.Value;`


Але Handler не має працювати з HttpContext. Для цього в Application:
```
public interface ICurrentUserService
{
    int? UserId { get; }
    bool IsAuthenticated { get; }
}
```
В API створюємо реалізацію через IHttpContextAccessor.

Тепер для створення допису в дипломній роботі тобі не потрібно передавати у Command ідентифікатор автора від клієнта:
`var authorId = _currentUserService.UserId;`
Це також запобігає ситуації, коли один користувач передає чужий ID, щоб створити допис від чужого імені.

Refresh token
```mermaid
sequenceDiagram
    autonumber
    participant Client
    participant API
    participant Database

    Client->>API: Login (email, password)
    API->>Database: Verify user
    API->>Database: Save refresh hash
    API-->>Client: Access + Refresh tokens

    Client->>API: Request + Access JWT

    Client->>API: Refresh token
    API->>Database: Rotate token
    API-->>Client: New token pair
```
```
public class RefreshToken
{
    public Guid Id { get; set; }

    public int UserId { get; set; }

    public string TokenHash { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public Guid FamilyId { get; set; }

    public Guid? ReplacedByTokenId { get; set; }

    public bool IsActive =>
        RevokedAtUtc == null &&
        DateTime.UtcNow < ExpiresAtUtc;
}
```
Генерація Refresh Token
На відміну від Access Token, Refresh Token не обов'язково має бути JWT.
```
public string GenerateRefreshToken()
{
    byte[] randomBytes =
        RandomNumberGenerator.GetBytes(64);

    return Convert.ToBase64String(randomBytes);
}
```

Хешування:
```
public string HashRefreshToken(string token)
{
    byte[] bytes = Encoding.UTF8.GetBytes(token);

    return Convert.ToHexString(
        SHA256.HashData(bytes));
}
```
Під час кожного успішного refresh необхідно:
1. Перевірити хеш отриманого токена.
2. Переконатися, що токен не прострочений та не відкликаний.
3. Відкликати старий Refresh Token.
4. Створити новий Refresh Token у цій самій сім'ї.
5. Атомарно зберегти зміни.
6. Видати нові Access та Refresh Tokens.

##