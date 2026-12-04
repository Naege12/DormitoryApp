# DormitoryApp — доработка ЛР4 (ЛР5)

## Что было в ЛР4
- `LoginForm` — авторизация (student/student123, admin/admin123)
- `MainForm` — главная форма: фото общежития, CheckedListBox, TextBox комнаты, кнопки Подтвердить/Выйти
- Таблиц (DataGridView) в ЛР4 не было, поэтому для пункта 2 создана новая форма с таблицей.

## Что добавлено

### 1. Меню на ВСЕХ формах (MenuStrip)
На каждой форме (`LoginForm`, `MainForm`, `ResidentsForm`, `AboutForm`, `HelpForm`) добавлено одинаковое меню:

- **Файл → Выход** — `Application.Exit()`
- **Формы →**
  - Форма авторизации (`LoginForm`)
  - Главная форма (`MainForm`)
  - Таблица жильцов (`ResidentsForm`)
  
  Переход: открывается новая форма через `Show()` и текущая скрывается через `Hide()` (как в исходном коде ЛР4). Если вы уже на этой форме — показывается сообщение.
- **Справка →**
  - Справка... — открывает `HelpForm` (`ShowDialog`)
  - О программе... — открывает `AboutForm` (`ShowDialog`)

Новые формы:
- `AboutForm.cs / AboutForm.Designer.cs` — информация о программе (название, версия, назначение, список форм).
- `HelpForm.cs / HelpForm.Designer.cs` — справка: авторизация, главная форма, поиск по таблице, меню, горячие клавиши.

В `LoginForm.Designer.cs` и `MainForm.Designer.cs` контролы сдвинуты вниз на высоту меню (~28 px), `ClientSize` увеличен, добавлен `MainMenuStrip = menuStrip1`.

### 2. Поиск по таблице (BindingSource + TextBox + Label + Button)
Новая форма **`ResidentsForm`** — таблица жильцов:

- `residentsBindingSource` (BindingSource) — источник данных
- `residentsDataGridView` (DataGridView) — таблица, `DataSource = residentsBindingSource`
- `searchLabel` (Label) — «Поиск:»
- `searchTextBox` (TextBox) — поле ввода, `CueBannerText = "Введите ФИО, группу, комнату..."`
- `searchButton` (Button) — «Найти»
- Дополнительно: `resetSearchButton` («Сбросить»), `searchResultLabel` (результат поиска)

Данные: `BindingList<Resident>` (12 жильцов: Id, FullName, Group, Room, Faculty, Phone), заголовки столбцов на русском.

Логика поиска (`ResidentsForm.cs → FindInTable()`):
1. Берётся текст из `searchTextBox`, приводится к нижнему регистру.
2. Если пусто — сообщение «Введите текст для поиска».
3. Сбрасывается предыдущая подсветка.
4. Перебор всех строк и всех ячеек `DataGridViewRow.Cells`, проверка `Contains(query)` без учёта регистра.
5. При совпадении:
   - строка подсвечивается (`BackColor = LightYellow`, `ForeColor = DarkRed`),
   - `ClearSelection()`, `row.Selected = true`,
   - `FirstDisplayedScrollingRowIndex` — прокрутка к строке,
   - `CurrentCell` — фокус на первую ячейку,
   - `residentsBindingSource.Position = foundRowIndex` — синхронизация BindingSource,
   - в `searchResultLabel` — «Найдено в строке N: ...».
6. Если не найдено — сообщение в label и `MessageBox`.
7. Поиск также срабатывает по **Enter** в `searchTextBox` (`KeyDown`).

### Файлы проекта
Обновлён `DormitoryApp.csproj` — добавлены `AboutForm`, `HelpForm`, `ResidentsForm`, `Properties/AssemblyInfo.cs` (в исходных загрузках папки Properties не было, добавлена минимальная).

## Как запустить
1. Распакуйте архив, откройте `DormitoryApp.slnx` (или `.csproj`) в Visual Studio.
2. Нажмите F5 / Start.
3. Войдите: `student / student123` (или `admin / admin123`).
4. Проверьте меню на каждой форме: Формы → Таблица жильцов.
5. На форме таблицы введите, например, `ИС-21` или `101` или фамилию и нажмите «Найти» — строка подсветится.

## Структура
```
DormitoryApp/
  Program.cs
  LoginForm.cs / .Designer.cs / .resx
  MainForm.cs / .Designer.cs / .resx
  ResidentsForm.cs / .Designer.cs   ← новая, таблица + поиск
  AboutForm.cs / .Designer.cs       ← новая, О программе
  HelpForm.cs / .Designer.cs        ← новая, Справка
  DormitoryApp.csproj
  DormitoryApp.slnx
  App.config
  Properties/AssemblyInfo.cs
  dorm.jpg
```
