# АО Нефтеавтоматика — Приложение «Управление персоналом»

## Состав проекта

| Файл | Назначение |
|------|-----------|
| `NefteAvtomatika_DB.sql` | SQL-скрипт: создание БД, таблиц и тестовых данных |
| `DatabaseHelper.cs`      | Класс для работы с БД (все запросы) |
| `MainWindow.xaml / .cs`  | Главное окно (две вкладки: Сотрудники, Отделы) |
| `EmployeeDialog.xaml / .cs`  | Диалог добавления/редактирования сотрудника |
| `DepartmentDialog.xaml / .cs` | Диалог добавления/редактирования отдела |
| `ConnectionDialog.xaml / .cs` | Диалог настройки строки подключения |

---

## Шаг 1 — Создать базу данных в SSMS

1. Откройте **SQL Server Management Studio (SSMS)**
2. Подключитесь к вашему серверу
3. Откройте файл `NefteAvtomatika_DB.sql` (File → Open → File)
4. Нажмите **F5** (Execute)
5. В Object Explorer появится база данных **NefteAvtomatika** с таблицами

---

## Шаг 2 — Создать проект в Visual Studio

1. **Visual Studio** → New Project → **WPF App (.NET Framework)**
   - Name: `NefteAvtomatika`
   - Framework: .NET Framework 4.7.2 (или выше)

2. Скопируйте все `.xaml` и `.cs` файлы в папку проекта,
   заменив стандартные `MainWindow.xaml` и `MainWindow.xaml.cs`

3. В **Solution Explorer** добавьте существующие файлы:
   - ПКМ на проекте → Add → Existing Item → выберите все файлы

4. В свойствах каждого `.xaml.cs` убедитесь, что `Build Action = Page` для `.xaml`
   и `Compile` для `.cs`

---

## Шаг 3 — Подключить строку соединения

В файле `DatabaseHelper.cs` найдите строку:

```csharp
private static string connectionString =
    @"Server=.\SQLEXPRESS;Database=NefteAvtomatika;Integrated Security=True;";
```

Замените `.\SQLEXPRESS` на имя вашего SQL Server.

### Как узнать имя сервера?
В SSMS в диалоге подключения скопируйте значение поля **Server name**.

Примеры строк подключения:
```
Server=MYPC\SQLEXPRESS;Database=NefteAvtomatika;Integrated Security=True;
Server=localhost;Database=NefteAvtomatika;Integrated Security=True;
Server=192.168.1.10;Database=NefteAvtomatika;User Id=sa;Password=yourpwd;
```

Также строку подключения можно изменить прямо в приложении:
кнопка **«⚙ Подключение»** в правом верхнем углу.

---

## Функциональность приложения

### Вкладка «Сотрудники»
- Просмотр всех сотрудников с названием отдела
- **Добавить** — открывает форму с полями: ФИО, должность, телефон, дата приёма, отдел
- **Изменить** — редактировать выбранного сотрудника
- **Удалить** — удалить с подтверждением
- **Обновить** — перезагрузить список из БД

### Вкладка «Отделы»
- Просмотр всех отделов
- **Добавить / Изменить / Удалить** (нельзя удалить отдел, если в нём есть сотрудники)

---

## Структура БД

```
Departments
  ├─ DepartmentId  INT (PK, IDENTITY)
  ├─ Name          NVARCHAR(100)
  └─ Description   NVARCHAR(255)

Employees
  ├─ EmployeeId    INT (PK, IDENTITY)
  ├─ LastName      NVARCHAR(100)
  ├─ FirstName     NVARCHAR(100)
  ├─ MiddleName    NVARCHAR(100)
  ├─ Position      NVARCHAR(150)
  ├─ Phone         NVARCHAR(20)
  ├─ HireDate      DATE
  └─ DepartmentId  INT (FK → Departments)
```

---

## Зависимости

- .NET Framework 4.7.2+
- System.Data.SqlClient (входит в .NET Framework, дополнительно ничего устанавливать не нужно)
- SQL Server любой версии (Express, Developer, Standard)
