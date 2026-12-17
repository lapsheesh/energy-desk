# Права

|Маршрут|Гость|Dispatcher|Engineer|Manager|
|---|---|---|---|---|
|GET /health, /info, POST /api/auth/login|да|да|да|да|
|GET /api/auth/me, GET /api/tickets и /api/tickets/{id}|401|да|да|да|
|POST /api/tickets, PATCH /api/tickets/{id}/assignee|401|да|403|403|
|PATCH /api/tickets/{id}/status|401|403|только своё|403|

Для неназначенной записи попытка начала даёт 409. Вход доступен на /login, список на / после входа, /new предназначен для Dispatcher. Клиент хранит токен только в памяти вкладки. После F5 войдите заново. Swagger доступен в Development.

Dispatcher — оператор учёта (desk). Engineer — контролёр (field или second). Manager — руководитель (lead). После проверки пароля API выдаёт JWT на 30 минут.
