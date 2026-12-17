# ЛР4. Маршруты

АО «Татэнергосбыт» · Проверки узлов учёта

Разделить страницы и передавать группы заданий одной таблице.

**Среда проверки** — Node.js 26.13.1, Vue 3.5.47 и Vite 8.4.2.

## Результат

**Прямой переход на /new. Адрес получен из window.location.href**

![Прямой переход на /new. Адрес получен из window.location.href](images/04-1.png)

### Наблюдения

Маршруты /, /login и /new заданы в src/router.js. AppHeader общий. TicketTable получает строки через props. На главной странице две группы по одной записи.

```text
App.vue
├── AppHeader
└── main → router-view
    ├── /      → TicketList → TicketTable
    ├── /new   → TicketNew
    └── /login → Login

frontend/src/
├── App.vue, main.js, router.js, ticketsStore.js, domain.js
├── components/AppHeader.vue, TicketTable.vue
└── pages/TicketList.vue, TicketNew.vue, Login.vue
```

В текущей версии свойство называется items. Правило передачи данных — «таблица получает массив через props, источник — ticketsStore.js».

## Файлы проекта

[router.js](../../frontend/src/router.js) · [ticketsStore.js](../../frontend/src/ticketsStore.js) · [AppHeader.vue](../../frontend/src/components/AppHeader.vue) · [TicketTable.vue](../../frontend/src/components/TicketTable.vue) · [TicketList.vue](../../frontend/src/pages/TicketList.vue) · [TicketNew.vue](../../frontend/src/pages/TicketNew.vue) · [Login.vue](../../frontend/src/pages/Login.vue)

## Контрольные вопросы

### 1. Чем компонент отличается от страницы?

Страница списка отвечает за выбор данных и привязана к адресу. TicketTable не знает адреса и просто выводит полученную группу.

### 2. Для чего нужен router-view?

Это место вывода активного маршрута. При выборе /new на месте групп появляется форма, а навигация остаётся доступной.

### 3. Почему props нельзя использовать как локальное изменяемое хранилище?

Свойства передают данные от владельца к компоненту. Если таблица сама переставляет строки общего массива, порядок может измениться и в другой группе.

## К устной защите

Маршрут /new открывает страницу в браузере. POST создаёт запись на сервере. Данные принадлежат хранилищу. Таблица получает их через props. При смене страницы заменяется только содержимое RouterView, поэтому шапка остаётся.

[К перечню работ](README.md) · [Первый коммит этапа · a71cfba](https://github.com/lapsheesh/energy-desk/commit/a71cfba42aa2343e709a5d3dc4d6066ba0da7448)
