# Заявки на проверку узлов учёта электроэнергии

Лапшин Роман Алексеевич · ТРИС-3-23 · КГЭУ · Б1.В.ДЭ.01.02.02 · 2026/2027

Статус темы — запас, ждём утверждения.

Оператор учёта регистрирует обращение «Сверка показаний УУ-17» и назначает ответственного, а исполнитель отдельно подтверждает начало работы и затем закрывает запись.

Vue 3 · ASP.NET Core Web API · PostgreSQL

[Заявка на тему](docs/project-proposal.md) · [Техническое задание](docs/lab-01-requirements.md)

При подготовке материалов использован OpenAI Codex.

[ЛР2. Архитектура, модель, API и проверки](docs/architecture.md)

## Клиент

Node.js 26, npm 11. В папке frontend выполните `npm ci`, затем `npm run dev`. Откройте http://localhost:5173. Проверка сборки — `npm run build`.

## API

.NET SDK 10. Из backend выполните `dotnet restore`, затем `dotnet run --launch-profile http`. В Development откройте http://localhost:5000/swagger. Проверка процесса — GET /health, название и среда — GET /info.

## Отдельная база ЛР9

В пустой базе uc_sql последовательно выполните db/schema.sql, db/seed.sql и db/queries.sql. Для приложения используйте другую пустую базу. [Контрольные выборки](docs/reports/lab-09.md).

## База приложения

Задайте переменную ConnectionStrings__Default в терминале API. Формат строки — Host=127.0.0.1;Port=5433;Database=uc_app;Username=ИМЯ;Password=ПАРОЛЬ. Подставьте локальные значения. В backend выполните `dotnet tool install --global dotnet-ef --version 10.0.16`, если инструмент отсутствует, затем `dotnet ef database update`. Миграция сама создаёт справочники. Скрипты ЛР9 сюда не применять.
