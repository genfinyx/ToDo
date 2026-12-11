using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace To_Do
{
    internal static class TodoApiClient
    {
        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler
        {
            UseProxy = false,
            AllowAutoRedirect = false
        })
        {
            BaseAddress = new Uri("http://127.0.0.1:8080/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public static async Task<TodoSession> SignInAsync(string username, string password, bool rememberMe)
        {
            using (HttpResponseMessage response = await SendAsync(HttpMethod.Post, "api/auth/login",
                new Credentials { Username = username, Password = password, RememberMe = rememberMe }))
                return await ReadAsync<TodoSession>(response);
        }

        public static async Task RegisterAsync(string username, string password)
        {
            using (await SendAsync(HttpMethod.Post, "api/auth/register",
                new Credentials { Username = username, Password = password }))
            {
            }
        }

        public static async Task<TodoSession> RestoreAsync(string token)
        {
            using (HttpResponseMessage response = await SendAsync(HttpMethod.Get, "api/session", token: token))
            {
                TodoSession session = await ReadAsync<TodoSession>(response);
                session.Token = token;
                return session;
            }
        }

        public static async Task LogoutAsync(string token)
        {
            using (await SendAsync(HttpMethod.Post, "api/auth/logout", token: token))
            {
            }
        }

        public static async Task<List<TaskItem>> ReadTasksAsync(string token)
        {
            using (HttpResponseMessage response = await SendAsync(HttpMethod.Get, "api/tasks", token: token))
                return await ReadAsync<List<TaskItem>>(response);
        }

        public static async Task<TaskItem> SaveTaskAsync(string token, uint? id, string title,
            string description, bool isCompleted)
        {
            string path = id.HasValue ? TaskPath(id.Value) : "api/tasks";
            var input = new TaskInput { Title = title, Description = description, IsCompleted = isCompleted };

            try
            {
                using (HttpResponseMessage response = await SendAsync(id.HasValue ? HttpMethod.Put : HttpMethod.Post,
                    path, input, token))
                    return await ReadAsync<TaskItem>(response);
            }
            catch (TodoApiException ex) when (id.HasValue && ex.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public static async Task<bool> DeleteTaskAsync(string token, uint id)
        {
            try
            {
                using (await SendAsync(HttpMethod.Delete, TaskPath(id), token: token))
                    return true;
            }
            catch (TodoApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
        }

        private static string TaskPath(uint id)
        {
            return "api/tasks/" + id.ToString(CultureInfo.InvariantCulture);
        }

        private static async Task<HttpResponseMessage> SendAsync(
            HttpMethod method, string path, object payload = null, string token = null)
        {
            using (var request = new HttpRequestMessage(method, path))
            {
                if (token != null)
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                if (payload != null)
                {
                    using (var stream = new MemoryStream())
                    {
                        new DataContractJsonSerializer(payload.GetType()).WriteObject(stream, payload);
                        request.Content = new ByteArrayContent(stream.ToArray());
                    }
                    request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }

                HttpResponseMessage response = await Client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                    return response;

                using (response)
                {
                    string message = "Ошибка сервера (" + (int)response.StatusCode + ").";
                    try
                    {
                        ApiError error = await ReadAsync<ApiError>(response);
                        if (!string.IsNullOrWhiteSpace(error.Message))
                            message = error.Message;
                    }
                    catch (SerializationException)
                    {
                    }

                    throw new TodoApiException(response.StatusCode, message);
                }
            }
        }

        private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
        {
            using (Stream body = await response.Content.ReadAsStreamAsync())
                return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(body);
        }

        [DataContract]
        private sealed class Credentials
        {
            [DataMember(Name = "username")] public string Username { get; set; }
            [DataMember(Name = "password")] public string Password { get; set; }
            [DataMember(Name = "rememberMe")] public bool RememberMe { get; set; }
        }

        [DataContract]
        private sealed class TaskInput
        {
            [DataMember(Name = "title")] public string Title { get; set; }
            [DataMember(Name = "description")] public string Description { get; set; }
            [DataMember(Name = "isCompleted")] public bool IsCompleted { get; set; }
        }

        [DataContract]
        private sealed class ApiError
        {
            [DataMember(Name = "error")] public string Message { get; set; }
        }
    }

    internal sealed class TodoApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public TodoApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    [DataContract]
    internal sealed class TodoSession
    {
        [DataMember(Name = "userId")] public uint UserId { get; set; }
        [DataMember(Name = "token")] public string Token { get; set; }
        [DataMember(Name = "expiresAtUtc")] private string ExpiresAt { get; set; }

        public DateTimeOffset ExpiresAtUtc
        {
            get { return DateTimeOffset.Parse(ExpiresAt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal); }
        }
    }

    [DataContract]
    internal sealed class TaskItem
    {
        [DataMember(Name = "id")] public uint Id { get; set; }
        [DataMember(Name = "title")] public string Title { get; set; }
        [DataMember(Name = "description")] public string Description { get; set; }
        [DataMember(Name = "createdAtUtc")] private string CreatedAt { get; set; }
        [DataMember(Name = "isCompleted")] public bool IsCompleted { get; set; }

        public DateTime? CreatedAtUtc
        {
            get
            {
                return CreatedAt == null ? (DateTime?)null :
                    DateTime.Parse(CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            }
        }

        public override string ToString()
        {
            return (IsCompleted ? "Выполнено — " : "Ожидает — ") + Title;
        }
    }

    internal static class RememberedSession
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "To-Do", "session.dat");

        public static string Load()
        {
            try
            {
                byte[] encrypted = File.ReadAllBytes(FilePath);
                byte[] clear = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(clear);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
            catch (CryptographicException)
            {
                Clear();
                return null;
            }
        }

        public static void Save(string token)
        {
            byte[] encrypted = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(token), null, DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllBytes(FilePath, encrypted);
        }

        public static void Clear()
        {
            try
            {
                File.Delete(FilePath);
            }
            catch (DirectoryNotFoundException)
            {
            }
        }
    }
}
