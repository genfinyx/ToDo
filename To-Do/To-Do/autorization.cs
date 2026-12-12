using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace To_Do
{
    public partial class autorization : Form
    {
        public autorization()
        {
            InitializeComponent();
            rememberMeCheckBox.Visible = false;
        }

        private void showpasswordcheckbox_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showpasswordcheckbox.Checked;
        }

        private async void signInButton_Click(object sender, EventArgs e)
        {
            await AuthenticateAsync(false);
        }

        private async void registerButton_Click(object sender, EventArgs e)
        {
            await AuthenticateAsync(true);
        }

        private async Task AuthenticateAsync(bool register)
        {
            string username = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            string settings = Environment.GetEnvironmentVariable("TODO_DB_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(settings))
            {
                MessageBox.Show(this, "Задайте TODO_DB_CONNECTION_STRING и перезапустите программу.");
                return;
            }
            if (username.Length == 0 || username.Length > 100 ||
                string.IsNullOrWhiteSpace(password) || password.Length > 1024)
            {
                MessageBox.Show(this, "Проверьте логин и пароль.");
                return;
            }
            signInButton.Enabled = registerButton.Enabled = false;
            try
            {
                uint id = await Task.Run(() => AccessAccount(settings, username, password, register));
                if (IsDisposed) return;
                if (register)
                    MessageBox.Show(this, "Пользователь добавлен. Теперь можно войти.");
                else if (id == 0)
                    MessageBox.Show(this, "Неверный логин или пароль.");
                else
                    OpenTasks(id);
            }
            catch (MySqlException ex)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Number == 1062 ? "Логин уже занят." : "Ошибка подключения или запроса MySQL.");
            }
            catch (ArgumentException)
            {
                if (!IsDisposed) MessageBox.Show(this, "Проверьте формат строки подключения.");
            }
            finally
            {
                if (!IsDisposed) signInButton.Enabled = registerButton.Enabled = true;
            }
        }

        private static uint AccessAccount(string settings, string username, string password, bool register)
        {
            using (var connection = new MySqlConnection(settings))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.Parameters.AddWithValue("@username", username);
                if (register)
                {
                    byte[] salt = PasswordHasher.CreateSalt();
                    int iterations = PasswordHasher.DefaultIterations;
                    command.CommandText = @"INSERT INTO users (username, password_hash, password_salt, password_iterations)
                                            VALUES (@username, @hash, @salt, @iterations)";
                    command.Parameters.AddWithValue("@salt", salt);
                    command.Parameters.AddWithValue("@hash", PasswordHasher.HashPassword(password, salt, iterations));
                    command.Parameters.AddWithValue("@iterations", iterations);
                    command.ExecuteNonQuery();
                    return checked((uint)command.LastInsertedId);
                }
                command.CommandText = @"SELECT id, password_hash, password_salt, password_iterations
                                        FROM users WHERE username = @username";
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return 0;
                    bool valid = PasswordHasher.VerifyPassword(password, (byte[])reader["password_salt"],
                        Convert.ToInt32(reader["password_iterations"]), (byte[])reader["password_hash"]);
                    return valid ? Convert.ToUInt32(reader["id"]) : 0;
                }
            }
        }

        private void OpenTasks(uint id)
        {
            var form = new TaskForm(id);
            passwordTextBox.Clear();
            showpasswordcheckbox.Checked = false;
            form.FormClosed += (sender, args) =>
            {
                if (form.LogoutRequested) Show();
                else Close();
            };
            form.Show();
            Hide();
        }
    }
}
