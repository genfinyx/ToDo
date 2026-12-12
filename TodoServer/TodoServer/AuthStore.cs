using System;
using System.Security.Cryptography;
using MySql.Data.MySqlClient;

namespace TodoServer
{
    // ==========================================
    // Модели
    // ==========================================

    internal sealed class SessionInfo
    {
        public uint UserId { get; private set; }
        public DateTime ExpiresAtUtc { get; private set; }

        public SessionInfo(
            uint userId,
            DateTime expiresAtUtc)
        {
            UserId = userId;
            ExpiresAtUtc = expiresAtUtc;
        }
    }

    internal sealed class LoginResult
    {
        public uint UserId { get; private set; }
        public DateTime ExpiresAtUtc { get; private set; }
        public string Token { get; private set; }

        public LoginResult(
            uint userId,
            DateTime expiresAtUtc,
            string token)
        {
            UserId = userId;
            ExpiresAtUtc = expiresAtUtc;
            Token = token;
        }
    }

    // ==========================================
    // Авторизация и сессии
    // ==========================================

    internal sealed class AuthStore
    {
        private const int DefaultIterations = 600000;

        private readonly string connectionString;

        public AuthStore(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // ==========================================
        // Регистрация
        // ==========================================

        public void Register(
            string username,
            string password)
        {
            byte[] salt = RandomBytes(16);

            byte[] hash = HashPassword(
                password,
                salt,
                DefaultIterations);

            const string sql = @"
                INSERT INTO users
                (
                    username,
                    password_hash,
                    password_salt,
                    password_iterations
                )
                VALUES
                (
                    @username,
                    @hash,
                    @salt,
                    @iterations
                )";

            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command =
                    new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", username);

                    command.Parameters.AddWithValue(
                        "@hash", hash);

                    command.Parameters.AddWithValue(
                        "@salt", salt);

                    command.Parameters.AddWithValue(
                        "@iterations", DefaultIterations);

                    command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // Вход
        // ==========================================

        public LoginResult SignIn(
            string username,
            string password,
            bool rememberMe)
        {
            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                uint? userId = FindUser(
                    connection,
                    username,
                    password);

                if (!userId.HasValue)
                    return null;

                byte[] tokenBytes = RandomBytes(32);

                string token = BitConverter
                    .ToString(tokenBytes)
                    .Replace("-", "");

                byte[] tokenHash;

                using (var sha256 = SHA256.Create())
                {
                    tokenHash = sha256.ComputeHash(
                        tokenBytes);
                }

                const string sql = @"
                    INSERT INTO todo_sessions
                    (
                        token_hash,
                        user_id,
                        created_at_utc,
                        expires_at_utc
                    )
                    VALUES
                    (
                        @hash,
                        @userId,
                        UTC_TIMESTAMP(6),
                        TIMESTAMPADD(
                            SECOND,
                            @duration,
                            UTC_TIMESTAMP(6)
                        )
                    )";

                using (var command =
                    new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@hash", tokenHash);

                    command.Parameters.AddWithValue(
                        "@userId", userId.Value);

                    command.Parameters.AddWithValue(
                        "@duration",
                        rememberMe ? 86400 : 3600);

                    command.ExecuteNonQuery();
                }

                SessionInfo session = FindSession(
                    connection, tokenHash);

                if (session == null)
                {
                    throw new InvalidOperationException(
                        "Созданная сессия отсутствует.");
                }

                return new LoginResult(
                    userId.Value,
                    session.ExpiresAtUtc,
                    token);
            }
        }

        // ==========================================
        // Поиск сессии
        // ==========================================

        public SessionInfo FindSession(byte[] tokenHash)
        {
            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                return FindSession(connection, tokenHash);
            }
        }

        private static SessionInfo FindSession(
            MySqlConnection connection,
            byte[] tokenHash)
        {
            const string sql = @"
                SELECT user_id, expires_at_utc
                FROM todo_sessions
                WHERE token_hash = @hash
                  AND revoked_at_utc IS NULL
                  AND expires_at_utc > UTC_TIMESTAMP(6)";

            using (var command =
                new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue(
                    "@hash", tokenHash);

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    uint userId = Convert.ToUInt32(
                        reader["user_id"]);

                    DateTime expiresAtUtc =
                        DateTime.SpecifyKind(
                            Convert.ToDateTime(
                                reader["expires_at_utc"]),
                            DateTimeKind.Utc);

                    return new SessionInfo(
                        userId,
                        expiresAtUtc);
                }
            }
        }

        // ==========================================
        // Завершение сессии
        // ==========================================

        public void Revoke(byte[] tokenHash)
        {
            const string sql = @"
                UPDATE todo_sessions
                SET revoked_at_utc = UTC_TIMESTAMP(6)
                WHERE token_hash = @hash
                  AND revoked_at_utc IS NULL";

            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command =
                    new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@hash", tokenHash);

                    command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // Проверка пользователя
        // ==========================================

        private static uint? FindUser(
            MySqlConnection connection,
            string username,
            string password)
        {
            const string sql = @"
                SELECT
                    id,
                    password_hash,
                    password_salt,
                    password_iterations
                FROM users
                WHERE username = @username";

            using (var command =
                new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue(
                    "@username", username);

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        HashPassword(
                            password,
                            new byte[16],
                            DefaultIterations);

                        return null;
                    }

                    uint id = Convert.ToUInt32(
                        reader["id"]);

                    byte[] expected =
                        (byte[])reader["password_hash"];

                    byte[] salt =
                        (byte[])reader["password_salt"];

                    int iterations = checked(
                        (int)Convert.ToUInt32(
                            reader["password_iterations"]));

                    byte[] actual = HashPassword(
                        password,
                        salt,
                        iterations);

                    if (!FixedTimeEquals(actual, expected))
                        return null;

                    return id;
                }
            }
        }

        // ==========================================
        // Хеширование паролей
        // ==========================================

        private static byte[] HashPassword(
            string password,
            byte[] salt,
            int iterations)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }

        // ==========================================
        // Безопасное сравнение хешей
        // ==========================================

        private static bool FixedTimeEquals(
            byte[] actual,
            byte[] expected)
        {
            if (actual.Length != expected.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < actual.Length; i++)
            {
                difference |= actual[i] ^ expected[i];
            }

            return difference == 0;
        }

        // ==========================================
        // Генерация случайных байтов
        // ==========================================

        private static byte[] RandomBytes(int length)
        {
            byte[] bytes = new byte[length];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return bytes;
        }
    }
}