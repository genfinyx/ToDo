USE todo_app;

CREATE TABLE IF NOT EXISTS todo_sessions (
    token_hash BINARY(32) NOT NULL,
    user_id INT UNSIGNED NOT NULL,
    created_at_utc DATETIME(6) NOT NULL,
    expires_at_utc DATETIME(6) NOT NULL,
    revoked_at_utc DATETIME(6) DEFAULT NULL,
    PRIMARY KEY (token_hash),
    KEY ix_todo_sessions_user (user_id),
    KEY ix_todo_sessions_expiry (expires_at_utc),
    CONSTRAINT fk_todo_sessions_user FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
