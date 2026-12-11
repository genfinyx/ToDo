namespace To_Do
{
    partial class TaskForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sessionTimer = new System.Windows.Forms.Timer(this.components);
            this.taskListBox = new System.Windows.Forms.ListBox();
            this.logoutButton = new System.Windows.Forms.Button();
            this.createTaskButton = new System.Windows.Forms.Button();
            this.editTaskButton = new System.Windows.Forms.Button();
            this.deleteTaskButton = new System.Windows.Forms.Button();
            this.TaskPanel = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.label5 = new System.Windows.Forms.Label();
            this.searchTextBox = new System.Windows.Forms.TextBox();
            this.statusFilterComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.taskCompletedCheckBox = new System.Windows.Forms.CheckBox();
            this.cancelTaskButton = new System.Windows.Forms.Button();
            this.saveTaskButton = new System.Windows.Forms.Button();
            this.taskDateTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.taskDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.taskTitleTextBox = new System.Windows.Forms.TextBox();
            this.taskCountsLabel = new System.Windows.Forms.Label();
            this.TaskPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // sessionTimer
            // 
            this.sessionTimer.Interval = 1000;
            this.sessionTimer.Tick += new System.EventHandler(this.sessionTimer_Tick);
            // 
            // taskListBox
            // 
            this.taskListBox.BackColor = System.Drawing.Color.Wheat;
            this.taskListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.taskListBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskListBox.FormattingEnabled = true;
            this.taskListBox.ItemHeight = 28;
            this.taskListBox.Location = new System.Drawing.Point(0, 0);
            this.taskListBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.taskListBox.Name = "taskListBox";
            this.taskListBox.Size = new System.Drawing.Size(326, 460);
            this.taskListBox.TabIndex = 0;
            this.taskListBox.SelectedIndexChanged += new System.EventHandler(this.taskListBox_SelectedIndexChanged);
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.Color.Salmon;
            this.logoutButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.Location = new System.Drawing.Point(1253, 2);
            this.logoutButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(123, 35);
            this.logoutButton.TabIndex = 0;
            this.logoutButton.Text = "Выйти";
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // createTaskButton
            // 
            this.createTaskButton.BackColor = System.Drawing.Color.Linen;
            this.createTaskButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.createTaskButton.ForeColor = System.Drawing.Color.Black;
            this.createTaskButton.Location = new System.Drawing.Point(3, 2);
            this.createTaskButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.createTaskButton.Name = "createTaskButton";
            this.createTaskButton.Size = new System.Drawing.Size(160, 35);
            this.createTaskButton.TabIndex = 1;
            this.createTaskButton.Text = "Создать";
            this.createTaskButton.UseVisualStyleBackColor = false;
            this.createTaskButton.Click += new System.EventHandler(this.createTaskButton_Click);
            // 
            // editTaskButton
            // 
            this.editTaskButton.BackColor = System.Drawing.Color.Linen;
            this.editTaskButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.editTaskButton.ForeColor = System.Drawing.Color.Black;
            this.editTaskButton.Location = new System.Drawing.Point(168, 2);
            this.editTaskButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.editTaskButton.Name = "editTaskButton";
            this.editTaskButton.Size = new System.Drawing.Size(160, 35);
            this.editTaskButton.TabIndex = 2;
            this.editTaskButton.Text = "Изменить";
            this.editTaskButton.UseVisualStyleBackColor = false;
            this.editTaskButton.Click += new System.EventHandler(this.editTaskButton_Click);
            // 
            // deleteTaskButton
            // 
            this.deleteTaskButton.BackColor = System.Drawing.Color.Linen;
            this.deleteTaskButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteTaskButton.ForeColor = System.Drawing.Color.Black;
            this.deleteTaskButton.Location = new System.Drawing.Point(333, 2);
            this.deleteTaskButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.deleteTaskButton.Name = "deleteTaskButton";
            this.deleteTaskButton.Size = new System.Drawing.Size(160, 35);
            this.deleteTaskButton.TabIndex = 3;
            this.deleteTaskButton.Text = "Удалить";
            this.deleteTaskButton.UseVisualStyleBackColor = false;
            this.deleteTaskButton.Click += new System.EventHandler(this.deleteTaskButton_Click);
            // 
            // TaskPanel
            // 
            this.TaskPanel.Controls.Add(this.taskCountsLabel);
            this.TaskPanel.Controls.Add(this.deleteTaskButton);
            this.TaskPanel.Controls.Add(this.createTaskButton);
            this.TaskPanel.Controls.Add(this.editTaskButton);
            this.TaskPanel.Controls.Add(this.logoutButton);
            this.TaskPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TaskPanel.Location = new System.Drawing.Point(0, 0);
            this.TaskPanel.Name = "TaskPanel";
            this.TaskPanel.Size = new System.Drawing.Size(1379, 40);
            this.TaskPanel.TabIndex = 4;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 40);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.taskCompletedCheckBox);
            this.splitContainer1.Panel2.Controls.Add(this.cancelTaskButton);
            this.splitContainer1.Panel2.Controls.Add(this.saveTaskButton);
            this.splitContainer1.Panel2.Controls.Add(this.taskDateTextBox);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.taskDescriptionTextBox);
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Panel2.Controls.Add(this.taskTitleTextBox);
            this.splitContainer1.Size = new System.Drawing.Size(1379, 728);
            this.splitContainer1.SplitterDistance = 326;
            this.splitContainer1.TabIndex = 5;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.label5);
            this.splitContainer2.Panel1.Controls.Add(this.searchTextBox);
            this.splitContainer2.Panel1.Controls.Add(this.statusFilterComboBox);
            this.splitContainer2.Panel1.Controls.Add(this.label3);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.taskListBox);
            this.splitContainer2.Size = new System.Drawing.Size(326, 728);
            this.splitContainer2.SplitterDistance = 264;
            this.splitContainer2.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(18, 19);
            this.label5.Margin = new System.Windows.Forms.Padding(18, 16, 3, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 28);
            this.label5.TabIndex = 19;
            this.label5.Text = "Поиск";
            // 
            // searchTextBox
            // 
            this.searchTextBox.BackColor = System.Drawing.Color.Linen;
            this.searchTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchTextBox.Location = new System.Drawing.Point(22, 56);
            this.searchTextBox.Margin = new System.Windows.Forms.Padding(20, 0, 20, 8);
            this.searchTextBox.MaxLength = 200;
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(284, 35);
            this.searchTextBox.TabIndex = 17;
            this.searchTextBox.TextChanged += new System.EventHandler(this.searchTextBox_TextChanged);
            // 
            // statusFilterComboBox
            // 
            this.statusFilterComboBox.BackColor = System.Drawing.Color.Linen;
            this.statusFilterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusFilterComboBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusFilterComboBox.FormattingEnabled = true;
            this.statusFilterComboBox.Items.AddRange(new object[] {
            "Все, Активные, Выполненные"});
            this.statusFilterComboBox.Location = new System.Drawing.Point(23, 152);
            this.statusFilterComboBox.Name = "statusFilterComboBox";
            this.statusFilterComboBox.Size = new System.Drawing.Size(281, 36);
            this.statusFilterComboBox.TabIndex = 18;
            this.statusFilterComboBox.SelectedIndexChanged += new System.EventHandler(this.statusFilterComboBox_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(18, 113);
            this.label3.Margin = new System.Windows.Forms.Padding(18, 16, 3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 28);
            this.label3.TabIndex = 17;
            this.label3.Text = "Фильтры";
            // 
            // taskCompletedCheckBox
            // 
            this.taskCompletedCheckBox.AutoSize = true;
            this.taskCompletedCheckBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskCompletedCheckBox.Location = new System.Drawing.Point(869, 106);
            this.taskCompletedCheckBox.Margin = new System.Windows.Forms.Padding(40, 20, 40, 20);
            this.taskCompletedCheckBox.Name = "taskCompletedCheckBox";
            this.taskCompletedCheckBox.Size = new System.Drawing.Size(146, 32);
            this.taskCompletedCheckBox.TabIndex = 16;
            this.taskCompletedCheckBox.Text = "Выполнено";
            this.taskCompletedCheckBox.UseVisualStyleBackColor = true;
            // 
            // cancelTaskButton
            // 
            this.cancelTaskButton.BackColor = System.Drawing.Color.Linen;
            this.cancelTaskButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cancelTaskButton.ForeColor = System.Drawing.Color.Black;
            this.cancelTaskButton.Location = new System.Drawing.Point(869, 500);
            this.cancelTaskButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cancelTaskButton.Name = "cancelTaskButton";
            this.cancelTaskButton.Size = new System.Drawing.Size(160, 35);
            this.cancelTaskButton.TabIndex = 15;
            this.cancelTaskButton.Text = "Отменить";
            this.cancelTaskButton.UseVisualStyleBackColor = false;
            this.cancelTaskButton.Click += new System.EventHandler(this.cancelTaskButton_Click);
            // 
            // saveTaskButton
            // 
            this.saveTaskButton.BackColor = System.Drawing.Color.Linen;
            this.saveTaskButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.saveTaskButton.ForeColor = System.Drawing.Color.Black;
            this.saveTaskButton.Location = new System.Drawing.Point(703, 500);
            this.saveTaskButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.saveTaskButton.Name = "saveTaskButton";
            this.saveTaskButton.Size = new System.Drawing.Size(160, 35);
            this.saveTaskButton.TabIndex = 12;
            this.saveTaskButton.Text = "Сохранить";
            this.saveTaskButton.UseVisualStyleBackColor = false;
            this.saveTaskButton.Click += new System.EventHandler(this.saveTaskButton_Click);
            // 
            // taskDateTextBox
            // 
            this.taskDateTextBox.BackColor = System.Drawing.Color.Linen;
            this.taskDateTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskDateTextBox.Location = new System.Drawing.Point(174, 104);
            this.taskDateTextBox.Margin = new System.Windows.Forms.Padding(20, 0, 20, 8);
            this.taskDateTextBox.MaxLength = 200;
            this.taskDateTextBox.Name = "taskDateTextBox";
            this.taskDateTextBox.ReadOnly = true;
            this.taskDateTextBox.Size = new System.Drawing.Size(668, 35);
            this.taskDateTextBox.TabIndex = 14;
            this.taskDateTextBox.Text = "Текущая дата и время";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 12F);
            this.label4.Location = new System.Drawing.Point(12, 143);
            this.label4.Margin = new System.Windows.Forms.Padding(18, 8, 3, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 28);
            this.label4.TabIndex = 13;
            this.label4.Text = "Описание";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 12F);
            this.label2.Location = new System.Drawing.Point(12, 107);
            this.label2.Margin = new System.Windows.Forms.Padding(18, 8, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 28);
            this.label2.TabIndex = 11;
            this.label2.Text = "Дата создания: ";
            // 
            // taskDescriptionTextBox
            // 
            this.taskDescriptionTextBox.BackColor = System.Drawing.Color.Linen;
            this.taskDescriptionTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskDescriptionTextBox.Location = new System.Drawing.Point(17, 179);
            this.taskDescriptionTextBox.Margin = new System.Windows.Forms.Padding(20, 0, 20, 8);
            this.taskDescriptionTextBox.MaxLength = 200;
            this.taskDescriptionTextBox.Multiline = true;
            this.taskDescriptionTextBox.Name = "taskDescriptionTextBox";
            this.taskDescriptionTextBox.ReadOnly = true;
            this.taskDescriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.taskDescriptionTextBox.Size = new System.Drawing.Size(1012, 311);
            this.taskDescriptionTextBox.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(18, 16, 3, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 28);
            this.label1.TabIndex = 9;
            this.label1.Text = "Название задачи";
            // 
            // taskTitleTextBox
            // 
            this.taskTitleTextBox.BackColor = System.Drawing.Color.Linen;
            this.taskTitleTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskTitleTextBox.Location = new System.Drawing.Point(17, 56);
            this.taskTitleTextBox.Margin = new System.Windows.Forms.Padding(20, 0, 20, 8);
            this.taskTitleTextBox.MaxLength = 200;
            this.taskTitleTextBox.Name = "taskTitleTextBox";
            this.taskTitleTextBox.ReadOnly = true;
            this.taskTitleTextBox.Size = new System.Drawing.Size(1012, 35);
            this.taskTitleTextBox.TabIndex = 8;
            // 
            // taskCountsLabel
            // 
            this.taskCountsLabel.AutoSize = true;
            this.taskCountsLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.taskCountsLabel.Location = new System.Drawing.Point(514, 5);
            this.taskCountsLabel.Margin = new System.Windows.Forms.Padding(18, 16, 3, 8);
            this.taskCountsLabel.Name = "taskCountsLabel";
            this.taskCountsLabel.Size = new System.Drawing.Size(20, 28);
            this.taskCountsLabel.TabIndex = 20;
            this.taskCountsLabel.Text = "-";
            // 
            // TaskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(1379, 768);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.TaskPanel);
            this.Name = "TaskForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главная";
            this.TaskPanel.ResumeLayout(false);
            this.TaskPanel.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer sessionTimer;
        private System.Windows.Forms.ListBox taskListBox;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button createTaskButton;
        private System.Windows.Forms.Button editTaskButton;
        private System.Windows.Forms.Button deleteTaskButton;
        private System.Windows.Forms.Panel TaskPanel;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button cancelTaskButton;
        private System.Windows.Forms.Button saveTaskButton;
        private System.Windows.Forms.TextBox taskDateTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox taskDescriptionTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox taskTitleTextBox;
        private System.Windows.Forms.CheckBox taskCompletedCheckBox;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox statusFilterComboBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Label taskCountsLabel;
    }
}