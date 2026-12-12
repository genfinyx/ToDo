using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        private bool requestBusy;
        private readonly TodoSession session;
        private readonly DateTimeOffset sessionEndsAtUtc;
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

        internal TaskForm(TodoSession session) : this()
        {
            this.session = session;
            sessionEndsAtUtc = session.ExpiresAtUtc;
            sessionTimer.Interval = 1000;
            sessionTimer.Start();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            await RunApiAsync(
                () => TodoApiClient.ReadTasksAsync(session.Token),
                loadedTasks =>
                {
                    tasks = loadedTasks;
                    RefreshTaskList();
                });
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing &&
                !LogoutRequested &&
                !CanDiscardDraft())
            {
                e.Cancel = true;
            }

            base.OnFormClosing(e);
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

            await RunApiAsync(
                () => TodoApiClient.DeleteTaskAsync(session.Token, task.Id),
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

            await RunApiAsync(
                () => TodoApiClient.SaveTaskAsync(session.Token, original?.Id, title, description, isCompleted),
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

        private async void logoutButton_Click(object sender, EventArgs e)
        {
            if (!CanDiscardDraft())
                return;

            await RunApiAsync(async () =>
            {
                try
                {
                    await TodoApiClient.LogoutAsync(session.Token);
                    return true;
                }
                catch (Exception ex) when (ex is HttpRequestException ||
                                           ex is TaskCanceledException ||
                                           ex is TodoApiException)
                {
                    return false;
                }
            }, confirmed =>
            {
                string message = confirmed ? null :
                    "Вы вышли на этом компьютере. Сервер не подтвердил завершение сессии.";

                ReturnToSignIn(message);
            });
        }

        private void taskListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changingSelection || requestBusy || !EnsureSessionActive())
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
            if (changingSelection || requestBusy || statusFilterComboBox.SelectedIndex < 0 ||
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
            if (IsDisposed || LogoutRequested || session == null)
                return false;

            if (DateTimeOffset.UtcNow < sessionEndsAtUtc)
                return true;

            ReturnToSignIn("Сессия истекла. Войдите снова.");
            return false;
        }

        private void ReturnToSignIn(string message = null)
        {
            if (IsDisposed || LogoutRequested)
                return;

            sessionTimer.Stop();
            LogoutRequested = true;
            try
            {
                RememberedSession.Clear();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                message = (message == null ? "" : message + Environment.NewLine) +
                    "Не удалось удалить локальные данные автовхода.";
            }

            if (message != null)
                MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
        }

        private void UpdateControls()
        {
            bool viewing = editorMode == EditorMode.View;
            bool canUseEditor = session != null && !requestBusy;

            createTaskButton.Enabled = canUseEditor;
            logoutButton.Enabled = canUseEditor;
            editTaskButton.Enabled = canUseEditor && viewing && currentTask != null;
            deleteTaskButton.Enabled = editTaskButton.Enabled;
            taskListBox.Enabled = canUseEditor;
            statusFilterComboBox.Enabled = canUseEditor;
            searchTextBox.Enabled = canUseEditor && viewing;
            taskCompletedCheckBox.Enabled = canUseEditor && !viewing;
            taskTitleTextBox.ReadOnly = viewing || requestBusy;
            taskDescriptionTextBox.ReadOnly = viewing || requestBusy;
            saveTaskButton.Visible = !viewing;
            cancelTaskButton.Visible = !viewing;
            saveTaskButton.Enabled = canUseEditor && !viewing;
            cancelTaskButton.Enabled = saveTaskButton.Enabled;
        }

        private void UpdateTaskCounts()
        {
            int total = tasks.Count;
            int completed = 0;

            foreach (TaskItem task in tasks)
            {
                if (task.IsCompleted)
                    completed++;
            }

            int active = total - completed;

            taskCountsLabel.Text =
                $"Всего: {total}    Активных: {active}    Выполнено: {completed}";
        }

        private void RefreshTaskList(uint? selectedTaskId = null, int fallbackIndex = -1)
        {
            UpdateTaskCounts();
            string searchText = searchTextBox.Text.Trim();

            List<TaskItem> visibleTasks = tasks.FindAll(task => MatchesStatus(task, statusFilter) && MatchesSearch(task, searchText));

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

        private async Task RunApiAsync<T>(Func<Task<T>> work, Action<T> onSuccess)
        {
            if (requestBusy || !EnsureSessionActive())
                return;

            requestBusy = true;
            UpdateControls();

            try
            {
                T result = await work();
                if (EnsureSessionActive())
                    onSuccess(result);
            }
            catch (TodoApiException ex)
            {
                if (ex.StatusCode == HttpStatusCode.Unauthorized)
                    ReturnToSignIn(ex.Message);
                else if (!IsDisposed)
                    MessageBox.Show(this, ex.Message, Text);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                ex is SerializationException || ex is FormatException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Проверьте, что сервер To-Do запущен на 127.0.0.1:8080.", Text);
            }
            finally
            {
                requestBusy = false;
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

        private static bool MatchesSearch(TaskItem task, string searchText)
        {
            if (searchText.Length == 0)
                return true;

            string title = task.Title ?? "";
            string description = task.Description ?? "";

            return title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                || description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool MatchesStatus(TaskItem task, TaskStatusFilter filter)
        {
            return filter == TaskStatusFilter.All || task.IsCompleted == (filter == TaskStatusFilter.Completed);
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            RefreshTaskList(currentTask?.Id);
        }
    }
}
