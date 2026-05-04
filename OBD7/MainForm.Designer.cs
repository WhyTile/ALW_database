namespace OBD7

{

    partial class MainForm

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

            Книги = new TabPage();

            boxbooks = new GroupBox();

            label4 = new Label();

            label3 = new Label();

            label2 = new Label();

            label1 = new Label();

            btnAddBook = new Button();

            txtNewTitle = new TextBox();

            txtNewISBN = new TextBox();

            txtNewYear = new TextBox();

            btnBorrowBook = new Button();

            btnBackToMenu1 = new Button();

            btnSearchBook = new Button();

            label0 = new Label();

            btnBookStats = new Button();

            btnDeleteBook = new Button();

            txtBookID = new TextBox();

            dataGridView1 = new DataGridView();

            tabControl1 = new TabControl();

            Книги.SuspendLayout();

            boxbooks.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();

            tabControl1.SuspendLayout();

            SuspendLayout();

            // 

            // Книги

            // 

            Книги.Controls.Add(boxbooks);

            Книги.Controls.Add(dataGridView1);

            Книги.Location = new Point(4, 24);

            Книги.Name = "Книги";

            Книги.Padding = new Padding(3);

            Книги.Size = new Size(800, 582);

            Книги.TabIndex = 0;

            Книги.Text = "Книги";

            Книги.UseVisualStyleBackColor = true;

            // 

            // boxbooks

            // 

            boxbooks.Controls.Add(label4);

            boxbooks.Controls.Add(label3);

            boxbooks.Controls.Add(label2);

            boxbooks.Controls.Add(label1);

            boxbooks.Controls.Add(btnAddBook);

            boxbooks.Controls.Add(txtNewTitle);

            boxbooks.Controls.Add(txtNewISBN);

            boxbooks.Controls.Add(txtNewYear);

            boxbooks.Controls.Add(btnBorrowBook);

            boxbooks.Controls.Add(btnBackToMenu1);

            boxbooks.Controls.Add(btnSearchBook);

            boxbooks.Controls.Add(label0);

            boxbooks.Controls.Add(btnBookStats);

            boxbooks.Controls.Add(btnDeleteBook);

            boxbooks.Controls.Add(txtBookID);

            boxbooks.Location = new Point(0, 431);

            boxbooks.Margin = new Padding(3, 2, 3, 2);

            boxbooks.Name = "boxbooks";

            boxbooks.Padding = new Padding(3, 2, 3, 2);

            boxbooks.Size = new Size(792, 149);

            boxbooks.TabIndex = 2;

            boxbooks.TabStop = false;

            boxbooks.Text = "Керування Книжками";

            boxbooks.Enter += groupBox1_Enter;

            // 

            // label4

            // 

            label4.AutoSize = true;

            label4.Location = new Point(283, 0);

            label4.Name = "label4";

            label4.Size = new Size(91, 15);

            label4.TabIndex = 19;

            label4.Text = "Додати Книжку";

            // 

            // label3

            // 

            label3.AutoSize = true;

            label3.Location = new Point(336, 81);

            label3.Name = "label3";

            label3.Size = new Size(32, 15);

            label3.TabIndex = 18;

            label3.Text = "ISBN";

            // 

            // label2

            // 

            label2.AutoSize = true;

            label2.Location = new Point(336, 54);

            label2.Name = "label2";

            label2.Size = new Size(23, 15);

            label2.TabIndex = 17;

            label2.Text = "Рік";

            // 

            // label1

            // 

            label1.AutoSize = true;

            label1.Location = new Point(336, 25);

            label1.Name = "label1";

            label1.Size = new Size(39, 15);

            label1.TabIndex = 16;

            label1.Text = "Назва";

            label1.Click += label1_Click_1;

            // 

            // btnAddBook

            // 

            btnAddBook.Location = new Point(487, 17);

            btnAddBook.Name = "btnAddBook";

            btnAddBook.Size = new Size(55, 76);

            btnAddBook.TabIndex = 15;

            btnAddBook.Text = "Додати";

            btnAddBook.UseVisualStyleBackColor = true;

            btnAddBook.Click += btnAddBook_Click;

            // 

            // txtNewTitle

            // 

            txtNewTitle.Location = new Point(381, 17);

            txtNewTitle.Name = "txtNewTitle";

            txtNewTitle.Size = new Size(100, 23);

            txtNewTitle.TabIndex = 14;

            // 

            // txtNewISBN

            // 

            txtNewISBN.Location = new Point(381, 75);

            txtNewISBN.Name = "txtNewISBN";

            txtNewISBN.Size = new Size(100, 23);

            txtNewISBN.TabIndex = 13;

            // 

            // txtNewYear

            // 

            txtNewYear.Location = new Point(381, 46);

            txtNewYear.Name = "txtNewYear";

            txtNewYear.Size = new Size(100, 23);

            txtNewYear.TabIndex = 12;

            // 

            // btnBorrowBook

            // 

            btnBorrowBook.Location = new Point(93, 71);

            btnBorrowBook.Margin = new Padding(3, 2, 3, 2);

            btnBorrowBook.Name = "btnBorrowBook";

            btnBorrowBook.Size = new Size(82, 23);

            btnBorrowBook.TabIndex = 11;

            btnBorrowBook.Text = "Взяти";

            btnBorrowBook.UseVisualStyleBackColor = true;

            btnBorrowBook.Click += btnBorrowBook_Click;

            // 

            // btnBackToMenu1

            // 

            btnBackToMenu1.Location = new Point(678, 63);

            btnBackToMenu1.Name = "btnBackToMenu1";

            btnBackToMenu1.Size = new Size(106, 22);

            btnBackToMenu1.TabIndex = 10;

            btnBackToMenu1.Text = "Назад до меню";

            btnBackToMenu1.UseVisualStyleBackColor = true;

            btnBackToMenu1.Click += btnBackToMenu1_Click;

            // 

            // btnSearchBook

            // 

            btnSearchBook.Location = new Point(5, 71);

            btnSearchBook.Margin = new Padding(3, 2, 3, 2);

            btnSearchBook.Name = "btnSearchBook";

            btnSearchBook.Size = new Size(82, 22);

            btnSearchBook.TabIndex = 9;

            btnSearchBook.Text = "Пошук";

            btnSearchBook.UseVisualStyleBackColor = true;

            btnSearchBook.Click += btnSearchBook_Click;

            // 

            // label0

            // 

            label0.AutoSize = true;

            label0.Location = new Point(10, 25);

            label0.Name = "label0";

            label0.Size = new Size(143, 15);

            label0.TabIndex = 8;

            label0.Text = "Пошук (Назва або ISBN):";

            label0.Click += label2_Click;

            // 

            // btnBookStats

            // 

            btnBookStats.Location = new Point(181, 71);

            btnBookStats.Margin = new Padding(3, 2, 3, 2);

            btnBookStats.Name = "btnBookStats";

            btnBookStats.Size = new Size(82, 22);

            btnBookStats.TabIndex = 7;

            btnBookStats.Text = "Статистика";

            btnBookStats.UseVisualStyleBackColor = true;

            btnBookStats.Click += btnBookStats_Click;

            // 

            // btnDeleteBook

            // 

            btnDeleteBook.Location = new Point(93, 98);

            btnDeleteBook.Margin = new Padding(3, 2, 3, 2);

            btnDeleteBook.Name = "btnDeleteBook";

            btnDeleteBook.Size = new Size(82, 22);

            btnDeleteBook.TabIndex = 6;

            btnDeleteBook.Text = "Видалити";

            btnDeleteBook.UseVisualStyleBackColor = true;

            btnDeleteBook.Click += btnDeleteBook_Click;

            // 

            // txtBookID

            // 

            txtBookID.Location = new Point(6, 44);

            txtBookID.Margin = new Padding(3, 2, 3, 2);

            txtBookID.Name = "txtBookID";

            txtBookID.Size = new Size(257, 23);

            txtBookID.TabIndex = 5;

            txtBookID.TextChanged += txtID_TextChanged;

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

            // tabControl1

            // 

            tabControl1.Controls.Add(Книги);

            tabControl1.Location = new Point(-2, -1);

            tabControl1.Name = "tabControl1";

            tabControl1.SelectedIndex = 0;

            tabControl1.Size = new Size(808, 610);

            tabControl1.TabIndex = 1;

            // 

            // MainForm

            // 

            AutoScaleDimensions = new SizeF(7F, 15F);

            AutoScaleMode = AutoScaleMode.Font;

            BackColor = SystemColors.Control;

            ClientSize = new Size(800, 603);

            Controls.Add(tabControl1);

            Name = "MainForm";

            Text = "Бібліотека";

            Load += MainFormLoad;

            Книги.ResumeLayout(false);

            boxbooks.ResumeLayout(false);

            boxbooks.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();

            tabControl1.ResumeLayout(false);

            ResumeLayout(false);

        }



        #endregion



        private TabPage Книги;

        private GroupBox boxbooks;

        private Button btnBorrowBook;

        private Button btnBackToMenu1;

        private Button btnSearchBook;

        private Label label0;

        private Button btnBookStats;

        private Button btnDeleteBook;

        private TextBox txtBookID;

        private DataGridView dataGridView1;

        private TabControl tabControl1;

        private TextBox txtNewTitle;

        private TextBox txtNewISBN;

        private TextBox txtNewYear;

        private Label label2;

        private Label label1;

        private Button btnAddBook;

        private Label label3;

        private Label label4;

    }

}