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

- | Кількість збігів | FirstOrDefault | SingleOrDefault |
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