namespace To_Do
{
    partial class autorization
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.loginTextBox = new System.Windows.Forms.TextBox();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.signInButton = new System.Windows.Forms.Button();
            this.showpasswordcheckbox = new System.Windows.Forms.CheckBox();
            this.registerButton = new System.Windows.Forms.Button();
            this.rememberMeCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 49);
            this.label1.Margin = new System.Windows.Forms.Padding(40, 40, 3, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин";
            // 
            // loginTextBox
            // 
            this.loginTextBox.BackColor = System.Drawing.Color.Linen;
            this.loginTextBox.Location = new System.Drawing.Point(49, 102);
            this.loginTextBox.Margin = new System.Windows.Forms.Padding(40, 0, 40, 0);
            this.loginTextBox.Name = "loginTextBox";
            this.loginTextBox.Size = new System.Drawing.Size(376, 35);
            this.loginTextBox.TabIndex = 1;
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BackColor = System.Drawing.Color.Linen;
            this.passwordTextBox.Location = new System.Drawing.Point(49, 222);
            this.passwordTextBox.Margin = new System.Windows.Forms.Padding(40, 0, 40, 0);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(376, 35);
            this.passwordTextBox.TabIndex = 3;
            this.passwordTextBox.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 166);
            this.label2.Margin = new System.Windows.Forms.Padding(40, 20, 3, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль";
            // 
            // signInButton
            // 
            this.signInButton.BackColor = System.Drawing.Color.Linen;
            this.signInButton.Location = new System.Drawing.Point(49, 392);
            this.signInButton.Margin = new System.Windows.Forms.Padding(40, 20, 40, 40);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(376, 53);
            this.signInButton.TabIndex = 4;
            this.signInButton.Text = "Войти";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);
            // 
            // showpasswordcheckbox
            // 
            this.showpasswordcheckbox.AutoSize = true;
            this.showpasswordcheckbox.Location = new System.Drawing.Point(49, 283);
            this.showpasswordcheckbox.Margin = new System.Windows.Forms.Padding(40, 20, 40, 20);
            this.showpasswordcheckbox.Name = "showpasswordcheckbox";
            this.showpasswordcheckbox.Size = new System.Drawing.Size(197, 32);
            this.showpasswordcheckbox.TabIndex = 5;
            this.showpasswordcheckbox.Text = "Показать пароль";
            this.showpasswordcheckbox.UseVisualStyleBackColor = true;
            this.showpasswordcheckbox.CheckedChanged += new System.EventHandler(this.showpasswordcheckbox_CheckedChanged);
            // 
            // registerButton
            // 
            this.registerButton.BackColor = System.Drawing.Color.Linen;
            this.registerButton.Location = new System.Drawing.Point(49, 465);
            this.registerButton.Margin = new System.Windows.Forms.Padding(40, 20, 40, 40);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(376, 53);
            this.registerButton.TabIndex = 6;
            this.registerButton.Text = "Зарегистрироваться";
            this.registerButton.UseVisualStyleBackColor = false;
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // rememberMeCheckBox
            // 
            this.rememberMeCheckBox.AutoSize = true;
            this.rememberMeCheckBox.Location = new System.Drawing.Point(49, 332);
            this.rememberMeCheckBox.Margin = new System.Windows.Forms.Padding(40, 20, 40, 20);
            this.rememberMeCheckBox.Name = "rememberMeCheckBox";
            this.rememberMeCheckBox.Size = new System.Drawing.Size(192, 32);
            this.rememberMeCheckBox.TabIndex = 7;
            this.rememberMeCheckBox.Text = "Запомнить меня";
            this.rememberMeCheckBox.UseVisualStyleBackColor = true;
            // 
            // autorization
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(474, 565);
            this.Controls.Add(this.rememberMeCheckBox);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.showpasswordcheckbox);
            this.Controls.Add(this.signInButton);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.loginTextBox);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "autorization";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "To-Doshka";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.TextBox loginTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox showpasswordcheckbox;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.CheckBox rememberMeCheckBox;
    }
}

