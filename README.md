# ScooterServiceCRM

Навчальний проєкт IT STEP «Дашборд керівника та управління ресурсами» для майстерні електросамокатів. ASP.NET Core MVC (.NET 10), C#, Razor, EF Core і Microsoft SQL Server. Інтерфейс українською, з адаптивним дашбордом і таблицями.

- **Клієнти, самокати та заявки:** додавання, перегляд, редагування і видалення з підтвердженням. Клієнт може мати кілька самокатів, самокат — кілька заявок. Власника заявки визначає її самокат. Видалення запису з активними зв’язками блокується.
- **Якість даних:** унікальні серійні номери, перевірка полів на сервері та зовнішні ключі SQL Server. Для ціни використовуються десяткові числа з двома знаками. Демонстраційні контакти вигадані.
- **Дашборд:** кількість усіх клієнтів, кількість самокатів саме зі статусом «У ремонті» та сума цін **усіх** заявок, включно зі скасованими. Це загальна розрахункова вартість, а не фактично отримана виручка. Статуси самоката і заявки незалежні. Агрегати обчислюються запитами EF Core до SQL Server щоразу, коли сторінка відкривається, і змінюються після збереження та повторного відкриття Dashboard.

## Локальний запуск

Потрібні [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) та SQL Server 2022 або сумісна версія. SQL Server може вже працювати локально; Docker потрібен лише для наведеного сценарію з Compose (Linux-контейнери x64).

Відкрийте PowerShell у корені репозиторію. Якщо запускаєте SQL Server у контейнері, спочатку прийміть [ліцензію SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads):

```powershell
$env:ACCEPT_EULA = 'Y'
$secret = Read-Host 'Пароль локального SQL Server (введіть новий складний пароль)' -AsSecureString
$env:MSSQL_SA_PASSWORD = [pscredential]::new('sa', $secret).GetNetworkCredential().Password
docker compose up -d
docker compose logs sqlserver
```

Дочекайтеся повідомлення `SQL Server is now ready for client connections`. Не додавайте пароль у командний рядок або Git. Для вже налаштованого SQL Server адаптуйте адресу та обліковий запис; не запускайте другий екземпляр на тому самому порту.

```powershell
$cs = [System.Data.SqlClient.SqlConnectionStringBuilder]::new()
$cs.DataSource = 'tcp:127.0.0.1,1433'
$cs.InitialCatalog = 'ScooterServiceCRM'
$cs.UserID = 'sa'
$cs.Password = $env:MSSQL_SA_PASSWORD
$cs.Encrypt = $true
$cs.TrustServerCertificate = $true  # Лише локальна база з самопідписаним сертифікатом
$env:ConnectionStrings__Scooter = $cs.ConnectionString
dotnet tool restore
dotnet ef database update --project src/ScooterServiceCRM
dotnet run --project src/ScooterServiceCRM -- --urls http://127.0.0.1:5166
```

Відкрийте [дашборд](http://127.0.0.1:5166/) та [перевірку підключення до SQL Server](http://127.0.0.1:5166/health/ready). Застосунок не змінює схему під час звичайного запуску. Міграції лежать у `src/ScooterServiceCRM/Data/Migrations/`; готовий [ідемпотентний SQL-скрипт](database/migrations.sql) виконується у створеній базі `ScooterServiceCRM`. Після початкової міграції очікуйте **3 клієнти, 2 самокати в ремонті, 8 650,00 грн**.

Щоб просто зупинити локальну БД, виконайте `docker compose stop`: том і записи залишаться. Не використовуйте `down -v`, якщо дані потрібні.

## Перевірки

```bash
dotnet build src/ScooterServiceCRM -c Release
dotnet ef migrations has-pending-model-changes --project src/ScooterServiceCRM
```

Браузерний сценарій у [scripts/verify-browser.cjs](scripts/verify-browser.cjs) використовує Node.js і Playwright. Для перевірки потрібна окрема тестова БД із початковими демонстраційними даними; фаза `exercise` створює тимчасові записи, а `restart` перевіряє їх після перезапуску і видаляє. У каталозі проєкту: `npm install --no-save playwright`, `npx playwright install chromium`, `node scripts/verify-browser.cjs exercise`, перезапустіть застосунок, потім `node scripts/verify-browser.cjs restart`. За замовчуванням тест звертається до порту 5166.

## AWS

[Інструкція Elastic Beanstalk + RDS SQL Server](docs/aws.md) включає кошторис, приватну мережу, TLS, Secrets Manager, перевірки та вибіркове очищення. [Скрипт пакування](scripts/package-eb.sh) збирає ZIP для EB. **AWS-ресурси не створювалися**: придатний AWS-акаунт і кошторис не підтверджено. Хмарного URL та скриншотів AWS і видалення RDS немає. Не виставляйте цей навчальний застосунок без автентифікації у відкритий Інтернет.

## Результат локальної перевірки та скриншоти

Перевірено на справжньому **Microsoft SQL Server 2022 (16.0.4315.2)** і Chromium: Release-збірка без помилок і попереджень, створення схеми EF Core, повторне застосування міграцій без змін, `/health/ready` → HTTP 200, 12 операцій CRUD, блокування дубльованого серійного номера й видалення пов'язаних записів, збереження даних після перезапуску вебзастосунку. Під час редагування перевірено зміну всіх KPI (3 → 4 клієнти, 2 → 3 самокати в ремонті, 8 650,00 → 10 094,66 грн). Після видалення тимчасових записів дашборд повернувся до початкових значень.

| Сторінка | Реальний локальний знімок |
|---|---|
| Дашборд керівника | [dashboard.png](Screenshots/dashboard.png) |
| Самокати | [scooters.png](Screenshots/scooters.png) |
| Сервісні заявки | [service-requests.png](Screenshots/service-requests.png) |
| Дашборд на 390 px | [dashboard-mobile.png](Screenshots/dashboard-mobile.png) |
