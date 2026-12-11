# База данных

Скрипты в `Database/` воспроизводят структуру из `SHOW CREATE TABLE` без строк пользователей, задач и сессий. Для новой установки в MySQL Workbench откройте и выполните `001_schema.sql`, затем `002_sessions.sql`. Имя базы — `todo_app`. Скрипты создают отсутствующие таблицы, но не мигрируют изменённые вручную существующие таблицы.

```mermaid
erDiagram
    users ||--o{ todo_tasks : owns
    users ||--o{ todo_sessions : opens
    users {
        int id PK
        varchar username UK
        varbinary password_hash
        varbinary password_salt
        int password_iterations
    }
    todo_tasks {
        int id PK
        int user_id FK
        varchar title
        text description
        datetime created_at_utc
        boolean is_completed
    }
    todo_sessions {
        binary token_hash PK
        int user_id FK
        datetime created_at_utc
        datetime expires_at_utc
        datetime revoked_at_utc
    }
```

Для нового экземпляра администратор может выполнить в Workbench следующие команды. MySQL покажет сгенерированный пароль один раз. Сохраните его локально для настройки процесса TodoServer. Если пользователь уже существует, используйте его текущие реквизиты.

```sql
CREATE USER 'todo_server'@'localhost' IDENTIFIED BY RANDOM PASSWORD;
GRANT SELECT, INSERT ON todo_app.users TO 'todo_server'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE ON todo_app.todo_tasks TO 'todo_server'@'localhost';
GRANT SELECT, INSERT, UPDATE ON todo_app.todo_sessions TO 'todo_server'@'localhost';
SHOW GRANTS FOR 'todo_server'@'localhost';
```

TodoServer хранит PBKDF2-SHA256 хеш пароля с индивидуальной солью и числом итераций. Вход выдаёт случайный токен, а таблица сессий хранит его SHA256-хеш. Проверка сессии учитывает срок действия и отзыв. При работе с задачей SQL ограничивает запрос владельцем из проверенной сессии. Сохранение и обратное чтение задачи выполняются в одной транзакции.
