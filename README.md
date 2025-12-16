# Курсова робота: Хрестики-нулики (WinForms, OOP)

## Вимоги, які виконані
- ООП: інтерфейси, наслідування, поліморфізм, інкапсуляція
- Розподіл на рівні: UI (WinForms) / логіка (Domain) / дані (Data, JSON)
- Реєстрація та вхід
- Рейтинг + оновлення після гри
- Перегляд історії ігор
- Імітація БД через JSON (файли створюються автоматично)

## Як запустити (Windows)
### Visual Studio / Rider
Відкрий `TicTacToeCoursework.WinForms.csproj` і натисни Run.

### VS Code (Windows)
Відкрий папку проєкту і в терміналі:
dotnet run --project .\TicTacToeCoursework.WinForms.csproj

## Де зберігаються дані
Після першого запуску створиться папка:
bin\Debug\net8.0-windows\Data
- users.json
- games.json
