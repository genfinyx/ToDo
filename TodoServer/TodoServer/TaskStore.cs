using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace TodoServer
{
    // ==========================================
    // Модели задачи
    // ==========================================

    public sealed class TaskDto
    {
        public uint Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedAtUtc { get; set; }
        public bool IsCompleted { get; set; }
    }

    public sealed class TaskInput
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }

    // ==========================================
    // Работа с задачами
    // ==========================================

    internal sealed class TaskStore
    {
        private readonly string connectionString;

        public TaskStore(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // ==========================================
        // Получение списка задач
        // ==========================================

        public List<TaskDto> Read(uint userId)
        {
            const string sql = @"
                SELECT
                    id,
                    title,
                    description,
                    created_at_utc,
                    is_completed
                FROM todo_tasks
                WHERE user_id = @userId
                ORDER BY id DESC";

            var tasks = new List<TaskDto>();

            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command =
                    new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    using (var reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(ReadTask(reader));
                        }
                    }
                }
            }

            return tasks;
        }

        // ==========================================
        // Создание и изменение задачи
        // ==========================================

        public TaskDto Save(
            uint userId,
            uint? taskId,
            TaskInput input)
        {
            const string insert = @"
                INSERT INTO todo_tasks
                (
                    user_id,
                    title,
                    description,
                    created_at_utc,
                    is_completed
                )
                VALUES
                (
                    @userId,
                    @title,
                    @description,
                    UTC_TIMESTAMP(),
                    @isCompleted
                )";

            const string update = @"
                UPDATE todo_tasks
                SET
                    title = @title,
                    description = @description,
                    is_completed = @isCompleted
                WHERE id = @taskId
                  AND user_id = @userId";

            const string read = @"
                SELECT
                    id,
                    title,
                    description,
                    created_at_utc,
                    is_completed
                FROM todo_tasks
                WHERE id = @taskId
                  AND user_id = @userId";

            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var transaction =
                    connection.BeginTransaction())
                {
                    using (var command = new MySqlCommand(
                        taskId.HasValue ? update : insert,
                        connection,
                        transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@userId", userId);

                        command.Parameters.AddWithValue(
                            "@title", input.Title);

                        command.Parameters.AddWithValue(
                            "@description",
                            input.Description);

                        command.Parameters.AddWithValue(
                            "@isCompleted",
                            input.IsCompleted);

                        if (taskId.HasValue)
                        {
                            command.Parameters.AddWithValue(
                                "@taskId", taskId.Value);
                        }

                        int affected =
                            command.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            transaction.Rollback();
                            return null;
                        }

                        uint savedId = taskId.HasValue
                            ? taskId.Value
                            : checked(
                                (uint)command.LastInsertedId);

                        TaskDto saved;

                        using (var readCommand =
                            new MySqlCommand(
                                read,
                                connection,
                                transaction))
                        {
                            readCommand.Parameters.AddWithValue(
                                "@userId", userId);

                            readCommand.Parameters.AddWithValue(
                                "@taskId", savedId);

                            using (var reader =
                                readCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException(
                                        "Сохранённая задача отсутствует.");
                                }

                                saved = ReadTask(reader);
                            }
                        }

                        transaction.Commit();

                        return saved;
                    }
                }
            }
        }

        // ==========================================
        // Удаление задачи
        // ==========================================

        public bool Delete(
            uint userId,
            uint taskId)
        {
            const string sql = @"
                DELETE FROM todo_tasks
                WHERE id = @taskId
                  AND user_id = @userId";

            using (var connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command =
                    new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userId", userId);

                    command.Parameters.AddWithValue(
                        "@taskId", taskId);

                    return command.ExecuteNonQuery() != 0;
                }
            }
        }

        // ==========================================
        // Преобразование строки MySQL в объект
        // ==========================================

        private static TaskDto ReadTask(
            MySqlDataReader reader)
        {
            int date = reader.GetOrdinal(
                "created_at_utc");

            int description = reader.GetOrdinal(
                "description");

            DateTime? createdAtUtc = null;

            if (!reader.IsDBNull(date))
            {
                createdAtUtc = DateTime.SpecifyKind(
                    reader.GetDateTime(date),
                    DateTimeKind.Utc);
            }

            return new TaskDto
            {
                Id = Convert.ToUInt32(reader["id"]),

                Title = Convert.ToString(
                    reader["title"]),

                Description = reader.IsDBNull(description)
                    ? ""
                    : reader.GetString(description),

                CreatedAtUtc = createdAtUtc,

                IsCompleted = Convert.ToBoolean(
                    reader["is_completed"])
            };
        }
    }
}