# Данные проекта

По одному узлу учёта возможны повторные выезды. Период сверки указывается в описании задания. Пример справочника — 1, УУ-17.

```mermaid
erDiagram
 SITES ||--o{ TICKETS : location
 USERS ||--o{ TICKETS : author
 USERS |o--o{ TICKETS : assignee
 SITES {
  int id PK
  text name UK
 }
 USERS {
  int id PK
  text login UK
  text display_name
  text role
  text password_hash
 }
 TICKETS {
  int id PK
  text number UK
  varchar title
  varchar description
  int site_id FK
  text status
  timestamptz created_at
  int created_by_user_id FK
  int assignee_user_id FK
 }
```

## Ограничения
Обязательны все поля, кроме assignee_user_id. В момент создания контролёр ещё не выбран. site_id ссылается на sites.id. Оба пользовательских ключа ссылаются на users.id. Удаление связанных записей запрещено. Роли — Dispatcher, Engineer, Manager. Сервер сверяет роль назначаемого сотрудника.

Уникальный номер UC-000042 показывается в списке, числовой id 42 применяется в URL. Длина title после trim — 5–80, description — 10–500 символов. created_at хранит момент создания. CHECK ограничивает status значениями New, InProgress, Closed, Cancelled. Индексы по site_id и status помогают фильтрации.

## Проверка 3НФ
Значения атомарны. Ключи однопольные, частичных зависимостей нет. Название «УУ-17» зависит от ключа справочника, а имя исполнителя — от ключа пользователя. Эти атрибуты не дублируются в tickets. При переименовании объекта меняется одна строка sites, а не все заявки.
