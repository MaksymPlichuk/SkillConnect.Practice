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