using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace TodoServer
{
    internal static class Program
    {
        private const string Prefix =
            "http://127.0.0.1:8080/";

        private static AuthStore auth;
        private static TaskStore tasks;

        private static void Main(string[] args)
        {
            Console.Title = "To-Do Server";
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                string connectionString =
                    Environment.GetEnvironmentVariable(
                        "TODO_DB_CONNECTION_STRING");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    var configuration = ConfigurationManager
                        .ConnectionStrings["TodoDatabase"];

                    if (configuration != null)
                    {
                        connectionString =
                            configuration.ConnectionString;
                    }
                }

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "Не настроено подключение к MySQL.");
                }

                var mysql = new MySqlConnectionStringBuilder(
                    connectionString)
                {
                    UseAffectedRows = false,
                    ConnectionTimeout = 5,
                    DefaultCommandTimeout = 10
                };

                using (var connection =
                    new MySqlConnection(mysql.ConnectionString))
                {
                    connection.Open();
                    Console.WriteLine("[OK] MySQL connected");
                }

                auth = new AuthStore(mysql.ConnectionString);
                tasks = new TaskStore(mysql.ConnectionString);

                RunServer();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] " + ex.Message);
                Console.ReadLine();
            }
        }

        // ==========================================
        // Запуск сервера
        // ==========================================

        private static void RunServer()
        {
            using (var listener = new HttpListener())
            {
                var requests = new SemaphoreSlim(16);

                listener.Prefixes.Add(Prefix);
                listener.Start();

                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;

                    if (listener.IsListening)
                    {
                        listener.Stop();
                    }
                };

                Console.WriteLine("[OK] Server started");
                Console.WriteLine(Prefix);
                Console.WriteLine("Press Ctrl+C to stop");
                Console.WriteLine();

                while (listener.IsListening)
                {
                    requests.Wait();

                    HttpListenerContext context;

                    try
                    {
                        context = listener.GetContext();
                    }
                    catch (HttpListenerException)
                    {
                        requests.Release();

                        if (!listener.IsListening)
                            break;

                        throw;
                    }

                    Task.Run(async () =>
                    {
                        try
                        {
                            await ProcessAsync(context);
                        }
                        finally
                        {
                            requests.Release();
                        }
                    });
                }

                Console.WriteLine("Server stopped");
            }
        }

        // ==========================================
        // Обработка запросов
        // ==========================================

        private static async Task ProcessAsync(
            HttpListenerContext context)
        {
            try
            {
                context.Response.Headers["Cache-Control"] =
                    "no-store";

                Console.WriteLine(
                    "[" + context.Request.HttpMethod + "] " +
                    context.Request.Url.AbsolutePath);

                await RouteAsync(context);
            }
            catch (RequestException ex)
            {
                await TryWriteErrorAsync(
                    context.Response,
                    ex.Status,
                    ex.Message);
            }
            catch (MySqlException ex)
                when (ex.Number == 1062)
            {
                await TryWriteErrorAsync(
                    context.Response,
                    409,
                    "Логин уже занят.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(
                    "[MYSQL ERROR] " + ex.Number +
                    ": " + ex.Message);

                await TryWriteErrorAsync(
                    context.Response,
                    503,
                    "База данных недоступна или требует настройки.");
            }
            catch (Exception ex)
                when (ex is HttpListenerException ||
                      ex is IOException ||
                      ex is ObjectDisposedException)
            {
                // Клиент закрыл соединение.
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "[ERROR] " + ex.GetType().Name +
                    ": " + ex.Message);

                await TryWriteErrorAsync(
                    context.Response,
                    500,
                    "Ошибка сервера.");
            }
            finally
            {
                context.Response.Close();
            }
        }

        // ==========================================
        // Маршрутизация
        // ==========================================

        private static async Task RouteAsync(
            HttpListenerContext context)
        {
            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            string path = request.Url.AbsolutePath;
            string method = request.HttpMethod;

            // Проверка работы сервера

            if (method == "GET" && path == "/api/health")
            {
                await WriteJsonAsync(response, 200, new
                {
                    success = true,
                    message = "Server is running"
                });

                return;
            }

            // Регистрация и авторизация

            if (method == "POST" &&
                (path == "/api/auth/register" ||
                 path == "/api/auth/login"))
            {
                Credentials input =
                    await ReadJsonAsync<Credentials>(request);

                string username =
                    (input.Username ?? "").Trim();

                string password = input.Password ?? "";

                if (username.Length < 1 ||
                    username.Length > 100 ||
                    password.Length > 1024 ||
                    string.IsNullOrWhiteSpace(password))
                {
                    throw new RequestException(
                        400,
                        "Введите логин до 100 символов " +
                        "и пароль до 1024 символов.");
                }

                if (path == "/api/auth/register")
                {
                    auth.Register(username, password);

                    response.StatusCode = 201;
                    response.ContentLength64 = 0;

                    return;
                }

                LoginResult result = auth.SignIn(
                    username,
                    password,
                    input.RememberMe);

                if (result == null)
                {
                    throw new RequestException(
                        401,
                        "Неверный логин или пароль.");
                }

                await WriteJsonAsync(response, 200, new
                {
                    userId = result.UserId,
                    expiresAtUtc = FormatDate(
                        result.ExpiresAtUtc),
                    token = result.Token
                });

                return;
            }

            // Выход из аккаунта

            if (method == "POST" &&
                path == "/api/auth/logout")
            {
                auth.Revoke(ReadTokenHash(request));

                response.StatusCode = 204;
                response.ContentLength64 = 0;

                return;
            }

            // Проверка сессии

            if (method == "GET" &&
                path == "/api/session")
            {
                SessionInfo session =
                    RequireSession(request);

                await WriteJsonAsync(response, 200, new
                {
                    userId = session.UserId,
                    expiresAtUtc = FormatDate(
                        session.ExpiresAtUtc)
                });

                return;
            }

            // Получение списка задач

            if (method == "GET" &&
                path == "/api/tasks")
            {
                SessionInfo session =
                    RequireSession(request);

                var result = tasks.Read(session.UserId)
                    .Select(TaskPayload)
                    .ToArray();

                await WriteJsonAsync(
                    response, 200, result);

                return;
            }

            // Создание задачи

            if (method == "POST" &&
                path == "/api/tasks")
            {
                SessionInfo session =
                    RequireSession(request);

                TaskInput input =
                    await ReadTaskAsync(request);

                TaskDto saved = tasks.Save(
                    session.UserId,
                    null,
                    input);

                await WriteJsonAsync(
                    response, 201, TaskPayload(saved));

                return;
            }

            // Изменение и удаление задачи

            const string taskPrefix = "/api/tasks/";

            uint taskId;

            if (path.StartsWith(
                    taskPrefix,
                    StringComparison.Ordinal) &&
                uint.TryParse(
                    path.Substring(taskPrefix.Length),
                    out taskId) &&
                taskId != 0)
            {
                if (method == "PUT")
                {
                    SessionInfo session =
                        RequireSession(request);

                    TaskInput input =
                        await ReadTaskAsync(request);

                    TaskDto saved = tasks.Save(
                        session.UserId,
                        taskId,
                        input);

                    if (saved == null)
                    {
                        throw new RequestException(
                            404,
                            "Задача недоступна.");
                    }

                    await WriteJsonAsync(
                        response, 200, TaskPayload(saved));

                    return;
                }

                if (method == "DELETE")
                {
                    SessionInfo session =
                        RequireSession(request);

                    bool deleted = tasks.Delete(
                        session.UserId, taskId);

                    if (!deleted)
                    {
                        throw new RequestException(
                            404,
                            "Задача недоступна.");
                    }

                    response.StatusCode = 204;
                    response.ContentLength64 = 0;

                    return;
                }
            }

            throw new RequestException(
                404, "Маршрут не найден.");
        }

        // ==========================================
        // Сессии и токены
        // ==========================================

        private static SessionInfo RequireSession(
            HttpListenerRequest request)
        {
            SessionInfo session = auth.FindSession(
                ReadTokenHash(request));

            if (session == null)
            {
                throw new RequestException(
                    401,
                    "Сессия истекла или завершена. " +
                    "Войдите снова.");
            }

            return session;
        }

        private static byte[] ReadTokenHash(
            HttpListenerRequest request)
        {
            string header =
                request.Headers["Authorization"];

            const string scheme = "Bearer ";

            if (header == null ||
                !header.StartsWith(
                    scheme,
                    StringComparison.OrdinalIgnoreCase) ||
                header.Length != scheme.Length + 64)
            {
                throw new RequestException(
                    401,
                    "Требуется действующая сессия.");
            }

            string token = header.Substring(scheme.Length);

            byte[] tokenBytes = new byte[32];

            for (int i = 0; i < tokenBytes.Length; i++)
            {
                byte value;

                bool valid = byte.TryParse(
                    token.Substring(i * 2, 2),
                    NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture,
                    out value);

                if (!valid)
                {
                    throw new RequestException(
                        401,
                        "Требуется действующая сессия.");
                }

                tokenBytes[i] = value;
            }

            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(tokenBytes);
            }
        }

        // ==========================================
        // Проверка данных задачи
        // ==========================================

        private static async Task<TaskInput> ReadTaskAsync(
            HttpListenerRequest request)
        {
            TaskInput input =
                await ReadJsonAsync<TaskInput>(request);

            string title = (input.Title ?? "").Trim();
            string description = input.Description ?? "";

            if (title.Length < 1 ||
                title.Length > 200 ||
                Encoding.UTF8.GetByteCount(description) > 65535)
            {
                throw new RequestException(
                    400,
                    "Введите название от 1 до 200 символов " +
                    "и сократите описание.");
            }

            input.Title = title;
            input.Description = description;

            return input;
        }

        // ==========================================
        // Чтение JSON
        // ==========================================

        private static async Task<T> ReadJsonAsync<T>(
            HttpListenerRequest request)
            where T : class
        {
            string contentType = request.ContentType;

            if (contentType != null)
            {
                contentType = contentType.Split(
                    new[] { ';' }, 2)[0].Trim();
            }

            if (!string.Equals(
                    contentType,
                    "application/json",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new RequestException(
                    415,
                    "Ожидается Content-Type: application/json.");
            }

            const int limit = 128 * 1024;

            if (request.ContentLength64 > limit)
            {
                throw new RequestException(
                    413, "Слишком большой запрос.");
            }

            using (var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(10)))
            using (var body = new MemoryStream())
            {
                byte[] buffer = new byte[8192];

                try
                {
                    int bytesRead;

                    while ((bytesRead =
                        await request.InputStream.ReadAsync(
                            buffer,
                            0,
                            buffer.Length,
                            timeout.Token)) > 0)
                    {
                        if (body.Length + bytesRead > limit)
                        {
                            throw new RequestException(
                                413,
                                "Слишком большой запрос.");
                        }

                        body.Write(buffer, 0, bytesRead);
                    }

                    string text = Encoding.UTF8.GetString(
                        body.ToArray());

                    var json = new JavaScriptSerializer();

                    T result = json.Deserialize<T>(text);

                    if (result == null)
                    {
                        throw new RequestException(
                            400,
                            "Передайте JSON с данными запроса.");
                    }

                    return result;
                }
                catch (ArgumentException)
                {
                    throw new RequestException(
                        400, "Проверьте формат JSON.");
                }
                catch (InvalidOperationException)
                {
                    throw new RequestException(
                        400, "Проверьте формат JSON.");
                }
                catch (OperationCanceledException)
                {
                    throw new RequestException(
                        408,
                        "Истекло время чтения запроса.");
                }
            }
        }

        // ==========================================
        // Отправка JSON
        // ==========================================

        private static async Task WriteJsonAsync(
            HttpListenerResponse response,
            int status,
            object payload)
        {
            var json = new JavaScriptSerializer
            {
                MaxJsonLength = int.MaxValue
            };

            byte[] bytes = Encoding.UTF8.GetBytes(
                json.Serialize(payload));

            response.StatusCode = status;

            response.ContentType =
                "application/json; charset=utf-8";

            response.ContentLength64 = bytes.Length;

            await response.OutputStream.WriteAsync(
                bytes, 0, bytes.Length);
        }

        private static async Task TryWriteErrorAsync(
            HttpListenerResponse response,
            int status,
            string message)
        {
            try
            {
                await WriteJsonAsync(
                    response, status, new
                    {
                        error = message
                    });
            }
            catch (Exception ex)
                when (ex is HttpListenerException ||
                      ex is IOException ||
                      ex is ObjectDisposedException)
            {
                // Соединение уже закрыто.
            }
        }

        // ==========================================
        // Форматирование ответов
        // ==========================================

        private static string FormatDate(DateTime date)
        {
            return DateTime.SpecifyKind(
                date, DateTimeKind.Utc)
                .ToString("o", CultureInfo.InvariantCulture);
        }

        private static object TaskPayload(TaskDto task)
        {
            return new
            {
                id = task.Id,
                title = task.Title,
                description = task.Description,

                createdAtUtc = task.CreatedAtUtc.HasValue
                    ? FormatDate(task.CreatedAtUtc.Value)
                    : null,

                isCompleted = task.IsCompleted
            };
        }
    }

    // ==========================================
    // Модели
    // ==========================================

    public sealed class Credentials
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }

    internal sealed class RequestException : Exception
    {
        public int Status { get; private set; }

        public RequestException(
            int status,
            string message) : base(message)
        {
            Status = status;
        }
    }
}