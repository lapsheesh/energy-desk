# ЛР10. Проверки узлов учёта

Миграция InitialCreate применена в новой базе uc_app. POST 201, оба PATCH 200. После остановки и запуска API GET /api/tickets/1 вернул 200. SQL после перезапуска совпал с ответом.

```json
[[{"id":1,"number":"UC-000001","status":"InProgress","assignee_user_id":2}]]
```
