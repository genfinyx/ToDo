using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do
{
    public partial class autorization : Form
    {
        public autorization()
        {
            InitializeComponent();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            await RunAuthAsync(async () =>
            {
                string token = RememberedSession.Load();
                if (token == null)
                    return;

                TodoSession session;
                try
                {
                    session = await TodoApiClient.RestoreAsync(token);
                }
                catch (TodoApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    RememberedSession.Clear();
                    return;
                }

                if (!IsDisposed)
                    OpenTasksForm(session);
            });
        }

        private void showpasswordcheckbox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showpasswordcheckbox.Checked;
        }

        private void rememberMeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            // Выбор читается при входе.
        }

        private async void signInButton_Click(object sender, EventArgs e)
        {
            string username = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            if (!ValidateCredentials(username, password))
                return;

            bool rememberMe = rememberMeCheckBox.Checked;
            await RunAuthAsync(async () =>
            {
                TodoSession session = await TodoApiClient.SignInAsync(username, password, rememberMe);
                if (IsDisposed)
                    return;

                try
                {
                    RememberedSession.Clear();
                    if (rememberMe)
                        RememberedSession.Save(session.Token);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                    ex is CryptographicException)
                {
                    MessageBox.Show(this, "Не удалось обновить настройки автовхода на этом компьютере.", Text);
                }

                if (!IsDisposed)
                    OpenTasksForm(session);
            });
        }

        private async void registerButton_Click(object sender, EventArgs e)
        {
            string username = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            if (!ValidateCredentials(username, password))
                return;

            await RunAuthAsync(async () =>
            {
                await TodoApiClient.RegisterAsync(username, password);
                if (!IsDisposed)
                    MessageBox.Show(this, "Пользователь добавлен. Теперь можно войти.", Text);
            });
        }

        private bool ValidateCredentials(string username, string password)
        {
            if (username.Length > 0 && username.Length <= 100 &&
                !string.IsNullOrWhiteSpace(password) && password.Length <= 1024)
                return true;

            MessageBox.Show(this, "Введите логин до 100 символов и пароль до 1024 символов.", Text);
            return false;
        }

        private async Task RunAuthAsync(Func<Task> work)
        {
            SignInControlsEnabled(false);
            try
            {
                await work();
            }
            catch (TodoApiException ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, ex.Message, Text);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                ex is SerializationException || ex is FormatException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Проверьте, что сервер To-Do запущен на 127.0.0.1:8080.", Text);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                ex is CryptographicException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Не удалось прочитать данные автовхода на этом компьютере.", Text);
            }
            finally
            {
                if (!IsDisposed)
                    SignInControlsEnabled(true);
            }
        }

        private void SignInControlsEnabled(bool enabled)
        {
            signInButton.Enabled = enabled;
            registerButton.Enabled = enabled;
        }

        private void OpenTasksForm(TodoSession session)
        {
            var tasksForm = new TaskForm(session);

            passwordTextBox.Clear();
            showpasswordcheckbox.Checked = false;

            tasksForm.FormClosed += (closedForm, args) =>
            {
                if (tasksForm.LogoutRequested)
                {
                    Show();
                    passwordTextBox.Focus();
                }
                else
                {
                    Close();
                }
            };

            tasksForm.Show();
            Hide();
        }
    }
}
