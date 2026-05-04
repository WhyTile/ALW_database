namespace OBD7
{
    partial class AdminStatsForm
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
            tabControl1 = new TabControl();
            Книги = new TabPage();
            groupBox1 = new GroupBox();
            btnBackToMenu1 = new Button();
            btnSearch1 = new Button();
            labelID1 = new Label();
            btnDel1 = new Button();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            tabPage1 = new TabPage();
            groupBox2 = new GroupBox();
            btnBackToMenu2 = new Button();
            btnSearch2 = new Button();
            labelID2 = new Label();
            btnDel2 = new Button();
            textBox2 = new TextBox();
            dataGridView2 = new DataGridView();
            tabPage2 = new TabPage();
            groupBox3 = new GroupBox();
            btnBackToMenu3 = new Button();
            dataGridView3 = new DataGridView();
            tabControl1.SuspendLayout();
            Книги.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tabPage2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Книги);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, -2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 549);
            tabControl1.TabIndex = 2;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // Книги
            // 
            Книги.Controls.Add(groupBox1);
            Книги.Controls.Add(dataGridView1);
            Книги.Location = new Point(4, 24);
            Книги.Name = "Книги";
            Книги.Padding = new Padding(3);
            Книги.Size = new Size(792, 521);
            Книги.TabIndex = 0;
            Книги.Text = "Список Читачів";
            Книги.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnBackToMenu1);
            groupBox1.Controls.Add(btnSearch1);
            groupBox1.Controls.Add(labelID1);
            groupBox1.Controls.Add(btnDel1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(0, 431);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(792, 88);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Керування ";
            // 
            // btnBackToMenu1
            // 
            btnBackToMenu1.Location = new Point(678, 63);
            btnBackToMenu1.Name = "btnBackToMenu1";
            btnBackToMenu1.Size = new Size(106, 22);
            btnBackToMenu1.TabIndex = 10;
            btnBackToMenu1.Text = "Назад до меню";
            btnBackToMenu1.UseVisualStyleBackColor = true;
            btnBackToMenu1.Click += btnBackToMenu_Click;
            // 
            // btnSearch1
            // 
            btnSearch1.Location = new Point(3, 63);
            btnSearch1.Margin = new Padding(3, 2, 3, 2);
            btnSearch1.Name = "btnSearch1";
            btnSearch1.Size = new Size(82, 22);
            btnSearch1.TabIndex = 9;
            btnSearch1.Text = "Пошук";
            btnSearch1.UseVisualStyleBackColor = true;
            btnSearch1.Click += btnSearch1_Click;
            // 
            // labelID1
            // 
            labelID1.AutoSize = true;
            labelID1.Location = new Point(3, 17);
            labelID1.Name = "labelID1";
            labelID1.Size = new Size(139, 15);
            labelID1.TabIndex = 8;
            labelID1.Text = "Введіть дані для пошуку";
            // 
            // btnDel1
            // 
            btnDel1.Location = new Point(91, 63);
            btnDel1.Margin = new Padding(3, 2, 3, 2);
            btnDel1.Name = "btnDel1";
            btnDel1.Size = new Size(82, 22);
            btnDel1.TabIndex = 6;
            btnDel1.Text = "Видалити";
            btnDel1.UseVisualStyleBackColor = true;
            btnDel1.Click += btnDel1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(3, 34);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(170, 23);
            textBox1.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(792, 426);
            dataGridView1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(dataGridView2);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(792, 521);
            tabPage1.TabIndex = 1;
            tabPage1.Text = "Боржники";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnBackToMenu2);
            groupBox2.Controls.Add(btnSearch2);
            groupBox2.Controls.Add(labelID2);
            groupBox2.Controls.Add(btnDel2);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Location = new Point(0, 431);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(792, 88);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Керування";
            // 
            // btnBackToMenu2
            // 
            btnBackToMenu2.Location = new Point(678, 63);
            btnBackToMenu2.Name = "btnBackToMenu2";
            btnBackToMenu2.Size = new Size(106, 22);
            btnBackToMenu2.TabIndex = 10;
            btnBackToMenu2.Text = "Назад до меню";
            btnBackToMenu2.UseVisualStyleBackColor = true;
            btnBackToMenu2.Click += btnBackToMenu_Click;
            // 
            // btnSearch2
            // 
            btnSearch2.Location = new Point(3, 63);
            btnSearch2.Margin = new Padding(3, 2, 3, 2);
            btnSearch2.Name = "btnSearch2";
            btnSearch2.Size = new Size(82, 22);
            btnSearch2.TabIndex = 9;
            btnSearch2.Text = "Пошук";
            btnSearch2.UseVisualStyleBackColor = true;
            btnSearch2.Click += btnSearch2_Click;
            // 
            // labelID2
            // 
            labelID2.AutoSize = true;
            labelID2.Location = new Point(3, 17);
            labelID2.Name = "labelID2";
            labelID2.Size = new Size(139, 15);
            labelID2.TabIndex = 8;
            labelID2.Text = "Введіть дані для пошуку";
            // 
            // btnDel2
            // 
            btnDel2.Location = new Point(91, 63);
            btnDel2.Margin = new Padding(3, 2, 3, 2);
            btnDel2.Name = "btnDel2";
            btnDel2.Size = new Size(82, 22);
            btnDel2.TabIndex = 6;
            btnDel2.Text = "Видалити";
            btnDel2.UseVisualStyleBackColor = true;
            btnDel2.Click += btnDel2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(3, 34);
            textBox2.Margin = new Padding(3, 2, 3, 2);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(170, 23);
            textBox2.TabIndex = 5;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(792, 426);
            dataGridView2.TabIndex = 1;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox3);
            tabPage2.Controls.Add(dataGridView3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Size = new Size(792, 521);
            tabPage2.TabIndex = 2;
            tabPage2.Text = "Загальні цифри";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnBackToMenu3);
            groupBox3.Location = new Point(0, 431);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(792, 88);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Керування";
            // 
            // btnBackToMenu3
            // 
            btnBackToMenu3.Location = new Point(678, 63);
            btnBackToMenu3.Name = "btnBackToMenu3";
            btnBackToMenu3.Size = new Size(106, 22);
            btnBackToMenu3.TabIndex = 10;
            btnBackToMenu3.Text = "Назад до меню";
            btnBackToMenu3.UseVisualStyleBackColor = true;
            btnBackToMenu3.Click += btnBackToMenu_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(0, 0);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(792, 426);
            dataGridView3.TabIndex = 2;
            // 
            // AdminStatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 549);
            Controls.Add(tabControl1);
            Name = "AdminStatsForm";
            Text = "Вікно Адміна";
            Load += AdminStatsForm_Load;
            tabControl1.ResumeLayout(false);
            Книги.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tabPage2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Книги;
        private GroupBox groupBox1;
        private Button btnBackToMenu1;
        private DataGridView dataGridView1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox groupBox2;
        private Button btnBackToMenu2;
        private Button btnSearch2;
        private Label labelID2;
        private Button btnDel2;
        private TextBox textBox2;
        private DataGridView dataGridView2;
        private GroupBox groupBox3;
        private Button btnBackToMenu3;
        private DataGridView dataGridView3;
        private Button btnSearch1;
        private Label labelID1;
        private Button btnDel1;
        private TextBox textBox1;
    }
}