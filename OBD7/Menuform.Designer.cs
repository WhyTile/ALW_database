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
            btnReadersReportPdf = new Button();
            btnBooksReportPdf = new Button();
            btnReadersReport = new Button();
            btnOpenReport = new Button();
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
            boxstatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            boxstatus.Location = new Point(12, 37);
            boxstatus.Margin = new Padding(3, 2, 3, 2);
            boxstatus.Name = "boxstatus";
            boxstatus.Padding = new Padding(3, 2, 3, 2);
            boxstatus.Size = new Size(278, 80);
            boxstatus.TabIndex = 3;
            boxstatus.TabStop = false;
            boxstatus.Text = "Панель статусу";
            // 
            // labelrole
            // 
            labelrole.AutoSize = true;
            labelrole.Location = new Point(49, 47);
            labelrole.Name = "labelrole";
            labelrole.Size = new Size(0, 21);
            labelrole.TabIndex = 3;
            // 
            // labeluser
            // 
            labeluser.AutoSize = true;
            labeluser.Location = new Point(102, 26);
            labeluser.Name = "labeluser";
            labeluser.Size = new Size(0, 21);
            labeluser.TabIndex = 2;
            labeluser.Click += labeluser_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(6, 47);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(47, 21);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Роль:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(6, 26);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(96, 21);
            lblUser.TabIndex = 0;
            lblUser.Text = "Користувач:";
            lblUser.Click += lblUser_Click;
            // 
            // btnOpenMain
            // 
            btnOpenMain.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnOpenMain.Location = new Point(12, 121);
            btnOpenMain.Name = "btnOpenMain";
            btnOpenMain.Size = new Size(170, 30);
            btnOpenMain.TabIndex = 4;
            btnOpenMain.Text = "Каталог книг";
            btnOpenMain.UseVisualStyleBackColor = true;
            btnOpenMain.Click += btnOpenMain_Click;
            // 
            // btnDictionaries
            // 
            btnDictionaries.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnDictionaries.Location = new Point(12, 157);
            btnDictionaries.Name = "btnDictionaries";
            btnDictionaries.Size = new Size(170, 30);
            btnDictionaries.TabIndex = 5;
            btnDictionaries.Text = "Мій профіль";
            btnDictionaries.UseVisualStyleBackColor = true;
            btnDictionaries.Click += btnDictionaries_Click;
            // 
            // btnReturnBook
            // 
            btnReturnBook.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnReturnBook.Location = new Point(12, 193);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(170, 30);
            btnReturnBook.TabIndex = 6;
            btnReturnBook.Text = "Довідник";
            btnReturnBook.UseVisualStyleBackColor = true;
            btnReturnBook.Click += btnReturnBook_Click;
            // 
            // btnAdminStats
            // 
            btnAdminStats.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnAdminStats.Location = new Point(12, 229);
            btnAdminStats.Name = "btnAdminStats";
            btnAdminStats.Size = new Size(170, 30);
            btnAdminStats.TabIndex = 7;
            btnAdminStats.Text = "Статистика";
            btnAdminStats.UseVisualStyleBackColor = true;
            btnAdminStats.Click += btnAdminStats_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(btnReadersReportPdf);
            groupBox1.Controls.Add(btnBooksReportPdf);
            groupBox1.Controls.Add(btnReadersReport);
            groupBox1.Controls.Add(boxstatus);
            groupBox1.Controls.Add(btnOpenReport);
            groupBox1.Controls.Add(btnDictionaries);
            groupBox1.Controls.Add(btnAdminStats);
            groupBox1.Controls.Add(btnReturnBook);
            groupBox1.Controls.Add(btnOpenMain);
            groupBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(302, 349);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Інформаційна зона";
            // 
            // btnReadersReportPdf
            // 
            btnReadersReportPdf.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnReadersReportPdf.Location = new Point(188, 301);
            btnReadersReportPdf.Name = "btnReadersReportPdf";
            btnReadersReportPdf.Size = new Size(51, 30);
            btnReadersReportPdf.TabIndex = 24;
            btnReadersReportPdf.Text = "PDF";
            btnReadersReportPdf.UseVisualStyleBackColor = true;
            btnReadersReportPdf.Click += btnReadersReportPdf_Click;
            // 
            // btnBooksReportPdf
            // 
            btnBooksReportPdf.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnBooksReportPdf.Location = new Point(188, 265);
            btnBooksReportPdf.Name = "btnBooksReportPdf";
            btnBooksReportPdf.Size = new Size(51, 30);
            btnBooksReportPdf.TabIndex = 23;
            btnBooksReportPdf.Text = "PDF";
            btnBooksReportPdf.UseVisualStyleBackColor = true;
            btnBooksReportPdf.Click += btnBooksReportPdf_Click;
            // 
            // btnReadersReport
            // 
            btnReadersReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnReadersReport.Location = new Point(12, 301);
            btnReadersReport.Name = "btnReadersReport";
            btnReadersReport.Size = new Size(170, 30);
            btnReadersReport.TabIndex = 22;
            btnReadersReport.Text = "ЗВІТ: Читачі";
            btnReadersReport.UseVisualStyleBackColor = true;
            btnReadersReport.Click += btnReadersReport_Click;
            // 
            // btnOpenReport
            // 
            btnOpenReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnOpenReport.Location = new Point(12, 265);
            btnOpenReport.Name = "btnOpenReport";
            btnOpenReport.Size = new Size(170, 30);
            btnOpenReport.TabIndex = 21;
            btnOpenReport.Text = "ЗВІТ: Книги";
            btnOpenReport.UseVisualStyleBackColor = true;
            btnOpenReport.Click += btnOpenReport_Click;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ControlLight;
            groupBox3.Controls.Add(btnExit);
            groupBox3.Controls.Add(btnSwitchUser);
            groupBox3.Controls.Add(groupBox4);
            groupBox3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox3.Location = new Point(12, 367);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(302, 78);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Системні дії";
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnExit.Location = new Point(154, 38);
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
            btnSwitchUser.Location = new Point(6, 39);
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
            ClientSize = new Size(757, 447);
            Controls.Add(groupBox3);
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
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnExit;
        private Button btnSwitchUser;
        private Label labeluser;
        private Label labelrole;
        private Button btnOpenReport;
        private Button btnReadersReport;
        private Button btnBooksReportPdf;
        private Button btnReadersReportPdf;
    }
}