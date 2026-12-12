# HTTP API

Базовый адрес — `http://127.0.0.1:8080`. Для запроса с JSON укажите `Content-Type: application/json`. Защищённые маршруты принимают `Authorization: Bearer <токен>`.

| Метод и путь | Вход | Успех |
|---|---|---|
| GET /api/health | Без авторизации | 200, состояние HTTP-сервера |
| POST /api/auth/register | username, password | 201, пустое тело |
| POST /api/auth/login | username, password, rememberMe | 200, userId, token, expiresAtUtc |
| POST /api/auth/logout | Bearer, пустой POST с длиной 0 | 204 |
| GET /api/session | Bearer | 200, userId и expiresAtUtc |
| GET /api/tasks | Bearer | 200, массив своих задач |
| POST /api/tasks | Bearer; title, description, isCompleted | 201, созданная задача |
| PUT /api/tasks/{id} | Bearer; title, description, isCompleted | 200, изменённая задача |
| DELETE /api/tasks/{id} | Bearer | 204 |

Объект задачи содержит `id`, `title`, `description`, `createdAtUtc` и `isCompleted`. Даты передаются в UTC в формате ISO 8601. Название после обрезки пробелов — от 1 до 200 символов. Описание — до 65 535 байт UTF-8. Обычная сессия действует один час, с флагом rememberMe — 24 часа.

Ошибки приложения содержат поле `error`. Основные ответы — 400 при некорректных данных, 401 при ошибке входа или сессии, 404 для недоступной задачи, 409 при занятом логине и 503 при проблемах с MySQL.
