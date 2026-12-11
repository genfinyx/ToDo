using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace To_Do
{
    public partial class TaskForm : Form
    {
        private enum EditorMode { View, Create, Edit }
        private enum TaskStatusFilter { All, Active, Completed }

        private List<TaskItem> tasks = new List<TaskItem>();
        private EditorMode editorMode;
        private TaskStatusFilter statusFilter;
        private TaskItem currentTask;
        private bool changingSelection;
        private bool databaseBusy;
        private DateTimeOffset sessionEndsAtUtc;

        public uint UserId { get; }
        public bool LogoutRequested { get; private set; }

        public TaskForm()
        {
            InitializeComponent();

            taskTitleTextBox.MaxLength = 200;
            taskDateTextBox.Enabled = false;

            statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilterComboBox.Items.Clear();
            statusFilterComboBox.Items.AddRange(new[] { "Все", "Активные", "Выполненные" });
            statusFilterComboBox.SelectedIndex = (int)TaskStatusFilter.All;

            ShowTaskAt(-1);
        }

        public TaskForm(uint userId) : this()
        {
            UserId = userId;
            sessionEndsAtUtc = DateTimeOffset.UtcNow.AddHours(1);
            sessionTimer.Interval = 1000;
            sessionTimer.Start();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            await RunDatabaseAsync(
                "загрузки задач",
                connection => ReadTasks(connection, UserId),
                loadedTasks =>
                {
                    tasks = loadedTasks;
                    RefreshTaskList();
                });
        }

        private void createTaskButton_Click(object sender, EventArgs e)
        {
            if (!EnsureSessionActive() || !CanDiscardDraft() || IsDisposed)
                return;

            editorMode = EditorMode.Create;
            SetTaskSelection(-1);
            taskTitleTextBox.Clear();
            taskDescriptionTextBox.Clear();
            taskCompletedCheckBox.Checked = false;
            taskDateTextBox.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            UpdateControls();
            taskTitleTextBox.Focus();
        }

        private void editTaskButton_Click(object sender, EventArgs e)
        {
            if (currentTask == null || !EnsureSessionActive())
                return;

            editorMode = EditorMode.Edit;
            UpdateControls();
            taskTitleTextBox.Focus();
        }

        private async void deleteTaskButton_Click(object sender, EventArgs e)
        {
            if (currentTask == null || !EnsureSessionActive())
                return;

            TaskItem task = currentTask;
            int index = IndexOfCurrentTask();
            DialogResult answer = MessageBox.Show(this, "Удалить задачу «" + task.Title + "»?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes || IsDisposed)
                return;

            await RunDatabaseAsync(
                "удаления задачи",
                connection => DeleteTask(connection, UserId, task.Id),
                deleted =>
                {
                    tasks.Remove(task);
                    RefreshTaskList(fallbackIndex: index);

                    if (!deleted)
                        MessageBox.Show(this, "Задача уже недоступна.", Text);
                });
        }

        private async void saveTaskButton_Click(object sender, EventArgs e)
        {
            if (editorMode == EditorMode.View || !EnsureSessionActive())
                return;

            string title = taskTitleTextBox.Text.Trim();
            if (title.Length == 0 || title.Length > taskTitleTextBox.MaxLength)
            {
                MessageBox.Show(this, "Введите название от 1 до 200 символов.", Text);
                taskTitleTextBox.Focus();
                return;
            }

            TaskItem original = editorMode == EditorMode.Edit ? currentTask : null;
            int originalIndex = original == null ? -1 : tasks.IndexOf(original);
            string description = taskDescriptionTextBox.Text;
            bool isCompleted = taskCompletedCheckBox.Checked;

            await RunDatabaseAsync(
                "сохранения задачи",
                connection => SaveTask(connection, UserId, original, title, description, isCompleted),
                saved =>
                {
                    if (saved == null)
                    {
                        tasks.Remove(original);
                        RefreshTaskList();
                        editorMode = EditorMode.Create;
                        taskTitleTextBox.Text = title;
                        taskDescriptionTextBox.Text = description;
                        taskCompletedCheckBox.Checked = isCompleted;
                        taskDateTextBox.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                        MessageBox.Show(this, "Задача уже недоступна. Черновик можно сохранить как новую задачу.", Text);
                        return;
                    }

                    if (original == null)
                        tasks.Insert(0, saved);
                    else
                        tasks[originalIndex] = saved;

                    RefreshTaskList(saved.Id);
                });
        }

        private void cancelTaskButton_Click(object sender, EventArgs e)
        {
            ShowTaskAt(IndexOfCurrentTask());
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void taskListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changingSelection || databaseBusy || !EnsureSessionActive())
                return;

            int requestedIndex = taskListBox.SelectedIndex;
            bool canDiscard = CanDiscardDraft();
            if (IsDisposed)
                return;

            if (canDiscard)
                ShowTaskAt(requestedIndex);
            else
                SetTaskSelection(editorMode == EditorMode.Create ? -1 : IndexOfCurrentTask());
        }

        private void statusFilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changingSelection || databaseBusy || statusFilterComboBox.SelectedIndex < 0 ||
                !EnsureSessionActive())
                return;

            var requestedFilter = (TaskStatusFilter)statusFilterComboBox.SelectedIndex;
            bool canDiscard = CanDiscardDraft();
            if (IsDisposed)
                return;

            if (!canDiscard)
            {
                changingSelection = true;
                statusFilterComboBox.SelectedIndex = (int)statusFilter;
                changingSelection = false;
                return;
            }

            statusFilter = requestedFilter;
            RefreshTaskList(currentTask?.Id);
        }

        private void sessionTimer_Tick(object sender, EventArgs e)
        {
            EnsureSessionActive();
        }

        private bool EnsureSessionActive()
        {
            if (IsDisposed || LogoutRequested || UserId == 0)
                return false;

            if (DateTimeOffset.UtcNow < sessionEndsAtUtc)
                return true;

            sessionTimer.Stop();
            LogoutRequested = true;
            MessageBox.Show(this, "Сессия истекла. Войдите снова.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
            return false;
        }

        private void Logout()
        {
            sessionTimer.Stop();
            LogoutRequested = true;
            Close();
        }

        private void UpdateControls()
        {
            bool viewing = editorMode == EditorMode.View;
            bool canUseEditor = UserId != 0 && !databaseBusy;

            createTaskButton.Enabled = canUseEditor;
            editTaskButton.Enabled = canUseEditor && viewing && currentTask != null;
            deleteTaskButton.Enabled = editTaskButton.Enabled;
            taskListBox.Enabled = canUseEditor;
            statusFilterComboBox.Enabled = canUseEditor;
            taskCompletedCheckBox.Enabled = canUseEditor && !viewing;
            taskTitleTextBox.ReadOnly = viewing || databaseBusy;
            taskDescriptionTextBox.ReadOnly = viewing || databaseBusy;
            saveTaskButton.Visible = !viewing;
            cancelTaskButton.Visible = !viewing;
            saveTaskButton.Enabled = canUseEditor && !viewing;
            cancelTaskButton.Enabled = saveTaskButton.Enabled;
        }

        private void RefreshTaskList(uint? selectedTaskId = null, int fallbackIndex = -1)
        {
            List<TaskItem> visibleTasks = tasks.FindAll(task => MatchesStatus(task, statusFilter));

            changingSelection = true;
            taskListBox.BeginUpdate();
            try
            {
                taskListBox.Items.Clear();
                taskListBox.Items.AddRange(visibleTasks.ToArray());
            }
            finally
            {
                taskListBox.EndUpdate();
                changingSelection = false;
            }

            int index = visibleTasks.FindIndex(task => task.Id == selectedTaskId);
            ShowTaskAt(index >= 0 ? index : Math.Min(fallbackIndex, visibleTasks.Count - 1));
        }

        private void ShowTaskAt(int index)
        {
            SetTaskSelection(index);
            currentTask = taskListBox.SelectedItem as TaskItem;
            editorMode = EditorMode.View;

            taskTitleTextBox.Text = currentTask?.Title ?? "";
            taskDescriptionTextBox.Text = currentTask?.Description ?? "";
            taskCompletedCheckBox.Checked = currentTask?.IsCompleted ?? false;
            taskDateTextBox.Text = currentTask == null ? "" : FormatTaskDate(currentTask.CreatedAtUtc);

            UpdateControls();
        }

        private void SetTaskSelection(int index)
        {
            changingSelection = true;
            taskListBox.SelectedIndex = index;
            changingSelection = false;
        }

        private int IndexOfCurrentTask()
        {
            return currentTask == null ? -1 : taskListBox.Items.IndexOf(currentTask);
        }

        private bool CanDiscardDraft()
        {
            if (editorMode == EditorMode.View)
                return true;

            TaskItem original = editorMode == EditorMode.Edit ? currentTask : null;
            bool changed = taskTitleTextBox.Text != (original?.Title ?? "") ||
                taskDescriptionTextBox.Text != (original?.Description ?? "") ||
                taskCompletedCheckBox.Checked != (original?.IsCompleted ?? false);

            return !changed || MessageBox.Show(this, "Отбросить несохранённые изменения?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private async Task RunDatabaseAsync<T>(
            string operation, Func<MySqlConnection, T> work, Action<T> onSuccess)
        {
            if (databaseBusy || !EnsureSessionActive())
                return;

            databaseBusy = true;
            UpdateControls();

            try
            {
                string connectionString = Environment.GetEnvironmentVariable("TODO_DB_CONNECTION_STRING");
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    MessageBox.Show(this, "Задайте TODO_DB_CONNECTION_STRING и перезапустите программу.", Text);
                    return;
                }

                MySqlConnectionStringBuilder settings;
                try
                {
                    settings = new MySqlConnectionStringBuilder(connectionString) { UseAffectedRows = false };
                }
                catch (ArgumentException)
                {
                    MessageBox.Show(this, "Проверьте формат строки подключения TodoDb.", Text);
                    return;
                }
                T result = await Task.Run(() =>
                {
                    using (var connection = new MySqlConnection(settings.ConnectionString))
                    {
                        connection.Open();
                        return work(connection);
                    }
                });

                if (EnsureSessionActive())
                    onSuccess(result);
            }
            catch (MySqlException ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Ошибка " + operation + ". Код MySQL: " + ex.Number, Text);
            }
            catch (ConfigurationErrorsException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Проверьте конфигурацию App.config.", Text);
            }
            finally
            {
                databaseBusy = false;
                if (!IsDisposed)
                    UpdateControls();
            }
        }

        private static string FormatTaskDate(DateTime? date)
        {
            if (!date.HasValue)
                return "Дата не записана";

            return DateTime.SpecifyKind(date.Value, DateTimeKind.Utc)
                .ToLocalTime().ToString("dd.MM.yyyy HH:mm");
        }

        private static bool MatchesStatus(TaskItem task, TaskStatusFilter filter)
        {
            return filter == TaskStatusFilter.All || task.IsCompleted == (filter == TaskStatusFilter.Completed);
        }

        private static List<TaskItem> ReadTasks(MySqlConnection connection, uint userId)
        {
            const string sql = @"SELECT id, title, description, created_at_utc, is_completed
                                 FROM todo_tasks
                                 WHERE user_id = @userId
                                 ORDER BY id DESC";

            var tasks = new List<TaskItem>();
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);

                using (var reader = command.ExecuteReader())
                {
                    int date = reader.GetOrdinal("created_at_utc");
                    int description = reader.GetOrdinal("description");

                    while (reader.Read())
                    {
                        tasks.Add(new TaskItem(
                            reader.GetUInt32("id"),
                            reader.GetString("title"),
                            reader.IsDBNull(description) ? "" : reader.GetString(description),
                            reader.IsDBNull(date) ? (DateTime?)null : reader.GetDateTime(date),
                            reader.GetBoolean("is_completed")));
                    }
                }
            }

            return tasks;
        }

        private static TaskItem SaveTask(
            MySqlConnection connection, uint userId, TaskItem original, string title, string description,
            bool isCompleted)
        {
            const string insertSql = @"INSERT INTO todo_tasks (user_id, title, description, created_at_utc, is_completed)
                                      VALUES (@userId, @title, @description, @createdAt, @isCompleted)";
            const string updateSql = @"UPDATE todo_tasks
                                      SET title = @title, description = @description, is_completed = @isCompleted
                                      WHERE id = @taskId AND user_id = @userId";

            bool creating = original == null;
            using (var command = new MySqlCommand(creating ? insertSql : updateSql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@title", title);
                command.Parameters.AddWithValue("@description", description);
                command.Parameters.AddWithValue("@isCompleted", isCompleted);

                if (creating)
                {
                    DateTime now = DateTime.UtcNow;
                    DateTime createdAt = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));
                    command.Parameters.AddWithValue("@createdAt", createdAt);
                    command.ExecuteNonQuery();

                    return new TaskItem(checked((uint)command.LastInsertedId), title, description, createdAt, isCompleted);
                }

                command.Parameters.AddWithValue("@taskId", original.Id);
                return command.ExecuteNonQuery() == 0
                    ? null
                    : new TaskItem(original.Id, title, description, original.CreatedAtUtc, isCompleted);
            }
        }

        private static bool DeleteTask(MySqlConnection connection, uint userId, uint taskId)
        {
            const string sql = "DELETE FROM todo_tasks WHERE id = @taskId AND user_id = @userId";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@taskId", taskId);
                return command.ExecuteNonQuery() != 0;
            }
        }

        private sealed class TaskItem
        {
            public uint Id { get; }
            public string Title { get; }
            public string Description { get; }
            public DateTime? CreatedAtUtc { get; }
            public bool IsCompleted { get; }

            public TaskItem(uint id, string title, string description, DateTime? createdAtUtc, bool isCompleted)
            {
                Id = id;
                Title = title;
                Description = description;
                CreatedAtUtc = createdAtUtc;
                IsCompleted = isCompleted;
            }

            public override string ToString()
            {
                return (IsCompleted ? "Выполнено — " : "Ожидает — ") + Title;
            }
        }
    }
}
