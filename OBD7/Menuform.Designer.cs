namespace OBD7
{
    partial class Menuform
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
            boxstatus = new GroupBox();
            labelrole = new Label();
            labeluser = new Label();
            lblStatus = new Label();
            lblUser = new Label();
            btnOpenMain = new Button();
            btnDictionaries = new Button();
            btnReturnBook = new Button();
            btnAdminStats = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            btnExit = new Button();
            btnSwitchUser = new Button();
            groupBox4 = new GroupBox();
            boxstatus.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // boxstatus
            // 
            boxstatus.BackColor = SystemColors.ControlLight;
            boxstatus.Controls.Add(labelrole);
            boxstatus.Controls.Add(labeluser);
            boxstatus.Controls.Add(lblStatus);
            boxstatus.Controls.Add(lblUser);
            boxstatus.Location = new Point(572, 370);
            boxstatus.Margin = new Padding(3, 2, 3, 2);
            boxstatus.Name = "boxstatus";
            boxstatus.Padding = new Padding(3, 2, 3, 2);
            boxstatus.Size = new Size(226, 80);
            boxstatus.TabIndex = 3;
            boxstatus.TabStop = false;
            boxstatus.Text = "Панель статусу";
            // 
            // labelrole
            // 
            labelrole.AutoSize = true;
            labelrole.Location = new Point(49, 47);
            labelrole.Name = "labelrole";
            labelrole.Size = new Size(0, 15);
            labelrole.TabIndex = 3;
            // 
            // labeluser
            // 
            labeluser.AutoSize = true;
            labeluser.Location = new Point(86, 23);
            labeluser.Name = "labeluser";
            labeluser.Size = new Size(0, 15);
            labeluser.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(6, 47);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Роль:";
            lblStatus.Click += label1_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(6, 23);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(74, 15);
            lblUser.TabIndex = 0;
            lblUser.Text = "Користувач:";
            lblUser.Click += lblUser_Click;
            // 
            // btnOpenMain
            // 
            btnOpenMain.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnOpenMain.Location = new Point(12, 91);
            btnOpenMain.Name = "btnOpenMain";
            btnOpenMain.Size = new Size(233, 43);
            btnOpenMain.TabIndex = 4;
            btnOpenMain.Text = "БІБЛІОТЕКА";
            btnOpenMain.UseVisualStyleBackColor = true;
            btnOpenMain.Click += btnOpenMain_Click;
            // 
            // btnDictionaries
            // 
            btnDictionaries.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnDictionaries.Location = new Point(12, 140);
            btnDictionaries.Name = "btnDictionaries";
            btnDictionaries.Size = new Size(233, 43);
            btnDictionaries.TabIndex = 5;
            btnDictionaries.Text = "МІЙ ПРОФІЛЬ";
            btnDictionaries.UseVisualStyleBackColor = true;
            btnDictionaries.Click += btnDictionaries_Click;
            // 
            // btnReturnBook
            // 
            btnReturnBook.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnReturnBook.Location = new Point(251, 91);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(233, 43);
            btnReturnBook.TabIndex = 6;
            btnReturnBook.Text = "ДОВІДНИК";
            btnReturnBook.UseVisualStyleBackColor = true;
            btnReturnBook.Click += btnReturnBook_Click;
            // 
            // btnAdminStats
            // 
            btnAdminStats.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnAdminStats.Location = new Point(251, 140);
            btnAdminStats.Name = "btnAdminStats";
            btnAdminStats.Size = new Size(233, 43);
            btnAdminStats.TabIndex = 7;
            btnAdminStats.Text = "СТАТИСТИКА БАЗИ ДАНИХ";
            btnAdminStats.UseVisualStyleBackColor = true;
            btnAdminStats.Click += btnAdminStats_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btnDictionaries);
            groupBox1.Controls.Add(btnAdminStats);
            groupBox1.Controls.Add(btnReturnBook);
            groupBox1.Controls.Add(btnOpenMain);
            groupBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(499, 210);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Інформаційна зона";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ControlLight;
            groupBox2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox2.Location = new Point(0, 206);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(511, 214);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Інформаційна зона";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ControlLight;
            groupBox3.Controls.Add(btnExit);
            groupBox3.Controls.Add(btnSwitchUser);
            groupBox3.Controls.Add(groupBox4);
            groupBox3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox3.Location = new Point(12, 320);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(166, 118);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Системні дії";
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnExit.Location = new Point(12, 73);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(142, 29);
            btnExit.TabIndex = 12;
            btnExit.Text = "Вихід із системи";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnSwitchUser
            // 
            btnSwitchUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnSwitchUser.Location = new Point(12, 38);
            btnSwitchUser.Name = "btnSwitchUser";
            btnSwitchUser.Size = new Size(142, 29);
            btnSwitchUser.TabIndex = 11;
            btnSwitchUser.Text = "Змінити користувача";
            btnSwitchUser.UseVisualStyleBackColor = true;
            btnSwitchUser.Click += btnSwitchUser_Click;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = SystemColors.ControlLight;
            groupBox4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox4.Location = new Point(0, 206);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(511, 214);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "Інформаційна зона";
            // 
            // Menuform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(boxstatus);
            Controls.Add(groupBox1);
            Name = "Menuform";
            Text = "АРМ БІБЛІОТЕКАРЯ: СИСТЕМА КЕРУВАННЯ";
            Load += Menuform_Load;
            boxstatus.ResumeLayout(false);
            boxstatus.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox boxstatus;
        private Label lblStatus;
        private Label lblUser;
        private Button btnOpenMain;
        private Button btnDictionaries;
        private Button btnReturnBook;
        private Button btnAdminStats;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnExit;
        private Button btnSwitchUser;
        private Label labeluser;
        private Label labelrole;
    }
}