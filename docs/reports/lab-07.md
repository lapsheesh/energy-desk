# ЛР7. Каркас сервера

АО «Татэнергосбыт» · Проверки узлов учёта

Запустить сервер проверок и открыть описание маршрутов Swagger.

**Среда проверки** — .NET SDK 10.0.405 и ASP.NET Core 10.

## Результат

После dotnet restore и сборки на localhost:5000 получены HTTP 200 по /health, /info, /swagger/index.html и /swagger/v1/swagger.json. Сервис возвращает АО «Татэнергосбыт» и среду Development.

## Файлы проекта

[Program.cs](../../backend/Program.cs) · [backend.csproj](../../backend/backend.csproj) · [launchSettings.json](../../backend/Properties/launchSettings.json) · [InfoController.cs](../../backend/Controllers/InfoController.cs) · [InfoService.cs](../../backend/Services/InfoService.cs)

## Контрольные вопросы

### 1. Чем .NET SDK отличается от ASP.NET Core?

Команды dotnet new, restore и build относятся к SDK. Обработку HTTP-запросов и выбор контроллера обеспечивает ASP.NET Core.

### 2. В чём роль контроллера, сервиса и DI?

Контроллер принимает запрос и формирует ответ. InfoService получает сведения о запущенной системе. DI передаёт экземпляр сервиса туда, где он нужен.

### 3. Почему успешный /health ещё не доказывает создание записи?

Для ответа ok не требуется создавать сверку и даже обращаться к таблицам. Эти возможности проверяются отдельными запросами.

## К устной защите

C# — язык, ASP.NET Core организует обработку HTTP. Контейнер DI создаёт зависимости и управляет временем их жизни. Ответ /health подтверждает работу процесса. На этапе каркаса ещё нет контроллера создания.

[К перечню работ](README.md) · [Первый коммит этапа · 67b576f](https://github.com/lapsheesh/energy-desk/commit/67b576faf834ada43e62e3a7444d45278123b9f2)
