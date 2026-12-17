# ЛР9. Проверки узлов учёта

База uc_sql, PostgreSQL 19.0, порт 5433. Применены schema.sql и seed.sql в новой базе. Учётные записи SQL-примера отключены. До и после pg_ctl restart результаты совпали. Ожидалось 1 открытых по фильтру, 4 строки соединения и 3 группы. Получено 1, 4 и 3.

```json
[
  [
    {
      "number": "UC-000001",
      "site_id": 3
    }
  ],
  [
    {
      "name": "УУ-17",
      "status": "InProgress",
      "number": "UC-000002"
    },
    {
      "name": "УУ-34",
      "status": "Closed",
      "number": "UC-000003"
    },
    {
      "name": "УУ-34",
      "status": "Cancelled",
      "number": "UC-000004"
    },
    {
      "name": "УУ-58",
      "status": "New",
      "number": "UC-000001"
    }
  ],
  [
    {
      "responsible": "Контролёр центра",
      "checks": "2"
    },
    {
      "responsible": "Без назначения",
      "checks": "1"
    },
    {
      "responsible": "Контролёр выездной",
      "checks": "1"
    }
  ]
]
```
