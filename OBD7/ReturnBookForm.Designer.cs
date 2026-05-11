namespace OBD7
{
    partial class ReturnBookForm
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
            Автори = new TabPage();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAddAuthor = new Button();
            txtAddAuthLastName = new TextBox();
            txtAddAuthMiddleName = new TextBox();
            txtAddAuthFirstName = new TextBox();
            btnBackToMenu1 = new Button();
            btnSearch1 = new Button();
            labelID1 = new Label();
            btnDel1 = new Button();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            Видавництва = new TabPage();
            groupBox2 = new GroupBox();
            label5 = new Label();
            Телефон = new Label();
            Адреса = new Label();
            label8 = new Label();
            btnAddPublisher = new Button();
            txtAddPubName = new TextBox();
            txtAddPubPhone = new TextBox();
            txtAddPubAddress = new TextBox();
            btnBackToMenu2 = new Button();
            btnSearch2 = new Button();
            labelID2 = new Label();
            btnDel2 = new Button();
            textBox2 = new TextBox();
            dataGridView2 = new DataGridView();
            Жанри = new TabPage();
            groupBox3 = new GroupBox();
            label6 = new Label();
            label10 = new Label();
            btnAddGenre = new Button();
            txtAddGenreName = new TextBox();
            btnBackToMenu3 = new Button();
            btnSearch3 = new Button();
            labelID3 = new Label();
            btnDel3 = new Button();
            textBox3 = new TextBox();
            dataGridView3 = new DataGridView();
            tabControl1.SuspendLayout();
            Автори.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            Видавництва.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            Жанри.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Автори);
            tabControl1.Controls.Add(Видавництва);
            tabControl1.Controls.Add(Жанри);
            tabControl1.Location = new Point(0, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 549);
            tabControl1.TabIndex = 3;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // Автори
            // 
            Автори.Controls.Add(groupBox1);
            Автори.Controls.Add(dataGridView1);
            Автори.Location = new Point(4, 24);
            Автори.Name = "Автори";
            Автори.Padding = new Padding(3);
            Автори.Size = new Size(792, 521);
            Автори.TabIndex = 0;
            Автори.Text = "Автори";
            Автори.UseVisualStyleBackColor = true;
            Автори.Click += Автори_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnAddAuthor);
            groupBox1.Controls.Add(txtAddAuthLastName);
            groupBox1.Controls.Add(txtAddAuthMiddleName);
            groupBox1.Controls.Add(txtAddAuthFirstName);
            groupBox1.Controls.Add(btnBackToMenu1);
            groupBox1.Controls.Add(btnSearch1);
            groupBox1.Controls.Add(labelID1);
            groupBox1.Controls.Add(btnDel1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(0, 431);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(786, 102);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Керування ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(267, -1);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 27;
            label4.Text = "Додати Автора";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(286, 70);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 26;
            label3.Text = "По батькові";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(286, 40);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 25;
            label2.Text = "Ім'я";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(286, 14);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 24;
            label1.Text = "Призвіще";
            // 
            // btnAddAuthor
            // 
            btnAddAuthor.Location = new Point(470, 8);
            btnAddAuthor.Name = "btnAddAuthor";
            btnAddAuthor.Size = new Size(55, 76);
            btnAddAuthor.TabIndex = 23;
            btnAddAuthor.Text = "Додати";
            btnAddAuthor.UseVisualStyleBackColor = true;
            btnAddAuthor.Click += btnAddAuthor_Click;
            // 
            // txtAddAuthLastName
            // 
            txtAddAuthLastName.Location = new Point(364, 8);
            txtAddAuthLastName.Name = "txtAddAuthLastName";
            txtAddAuthLastName.Size = new Size(100, 23);
            txtAddAuthLastName.TabIndex = 22;
            // 
            // txtAddAuthMiddleName
            // 
            txtAddAuthMiddleName.Location = new Point(364, 65);
            txtAddAuthMiddleName.Name = "txtAddAuthMiddleName";
            txtAddAuthMiddleName.Size = new Size(100, 23);
            txtAddAuthMiddleName.TabIndex = 21;
            // 
            // txtAddAuthFirstName
            // 
            txtAddAuthFirstName.Location = new Point(364, 37);
            txtAddAuthFirstName.Name = "txtAddAuthFirstName";
            txtAddAuthFirstName.Size = new Size(100, 23);
            txtAddAuthFirstName.TabIndex = 20;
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
            labelID1.Location = new Point(52, 14);
            labelID1.Name = "labelID1";
            labelID1.Size = new Size(49, 15);
            labelID1.TabIndex = 8;
            labelID1.Text = "Пошук:";
            labelID1.Click += labelID1_Click;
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
            textBox1.Visible = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(786, 426);
            dataGridView1.TabIndex = 0;
            // 
            // Видавництва
            // 
            Видавництва.Controls.Add(groupBox2);
            Видавництва.Controls.Add(dataGridView2);
            Видавництва.Location = new Point(4, 24);
            Видавництва.Name = "Видавництва";
            Видавництва.Size = new Size(792, 521);
            Видавництва.TabIndex = 1;
            Видавництва.Text = "Видавництва";
            Видавництва.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(Телефон);
            groupBox2.Controls.Add(Адреса);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(btnAddPublisher);
            groupBox2.Controls.Add(txtAddPubName);
            groupBox2.Controls.Add(txtAddPubPhone);
            groupBox2.Controls.Add(txtAddPubAddress);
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(267, 0);
            label5.Name = "label5";
            label5.Size = new Size(120, 15);
            label5.TabIndex = 35;
            label5.Text = "Додати Видавництво";
            // 
            // Телефон
            // 
            Телефон.AutoSize = true;
            Телефон.Location = new Point(302, 74);
            Телефон.Name = "Телефон";
            Телефон.Size = new Size(56, 15);
            Телефон.TabIndex = 34;
            Телефон.Text = "Телефон";
            // 
            // Адреса
            // 
            Адреса.AutoSize = true;
            Адреса.Location = new Point(302, 46);
            Адреса.Name = "Адреса";
            Адреса.Size = new Size(46, 15);
            Адреса.TabIndex = 33;
            Адреса.Text = "Адреса";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(302, 17);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 32;
            label8.Text = "Назва";
            // 
            // btnAddPublisher
            // 
            btnAddPublisher.Location = new Point(470, 9);
            btnAddPublisher.Name = "btnAddPublisher";
            btnAddPublisher.Size = new Size(55, 76);
            btnAddPublisher.TabIndex = 31;
            btnAddPublisher.Text = "Додати";
            btnAddPublisher.UseVisualStyleBackColor = true;
            btnAddPublisher.Click += btnAddPublisher_Click;
            // 
            // txtAddPubName
            // 
            txtAddPubName.Location = new Point(364, 9);
            txtAddPubName.Name = "txtAddPubName";
            txtAddPubName.Size = new Size(100, 23);
            txtAddPubName.TabIndex = 30;
            // 
            // txtAddPubPhone
            // 
            txtAddPubPhone.Location = new Point(364, 66);
            txtAddPubPhone.Name = "txtAddPubPhone";
            txtAddPubPhone.Size = new Size(100, 23);
            txtAddPubPhone.TabIndex = 29;
            // 
            // txtAddPubAddress
            // 
            txtAddPubAddress.Location = new Point(364, 38);
            txtAddPubAddress.Name = "txtAddPubAddress";
            txtAddPubAddress.Size = new Size(100, 23);
            txtAddPubAddress.TabIndex = 28;
            // 
            // btnBackToMenu2
            // 
            btnBackToMenu2.Location = new Point(678, 63);
            btnBackToMenu2.Name = "btnBackToMenu2";
            btnBackToMenu2.Size = new Size(106, 22);
            btnBackToMenu2.TabIndex = 10;
            btnBackToMenu2.Text = "Назад до меню";
            btnBackToMenu2.UseVisualStyleBackColor = true;
            btnBackToMenu2.Click += btnBackToMenu2_Click;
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
            labelID2.Location = new Point(43, 17);
            labelID2.Name = "labelID2";
            labelID2.Size = new Size(49, 15);
            labelID2.TabIndex = 8;
            labelID2.Text = "Пошук:";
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
            // Жанри
            // 
            Жанри.Controls.Add(groupBox3);
            Жанри.Controls.Add(dataGridView3);
            Жанри.Location = new Point(4, 24);
            Жанри.Name = "Жанри";
            Жанри.Size = new Size(792, 521);
            Жанри.TabIndex = 2;
            Жанри.Text = "Жанри";
            Жанри.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(btnAddGenre);
            groupBox3.Controls.Add(txtAddGenreName);
            groupBox3.Controls.Add(btnBackToMenu3);
            groupBox3.Controls.Add(btnSearch3);
            groupBox3.Controls.Add(labelID3);
            groupBox3.Controls.Add(btnDel3);
            groupBox3.Controls.Add(textBox3);
            groupBox3.Location = new Point(0, 431);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(792, 88);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Керування";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(267, 0);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 43;
            label6.Text = "Додати Жанр";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(268, 37);
            label10.Name = "label10";
            label10.Size = new Size(39, 15);
            label10.TabIndex = 40;
            label10.Text = "Назва";
            label10.Click += label10_Click;
            // 
            // btnAddGenre
            // 
            btnAddGenre.Location = new Point(413, 9);
            btnAddGenre.Name = "btnAddGenre";
            btnAddGenre.Size = new Size(55, 76);
            btnAddGenre.TabIndex = 39;
            btnAddGenre.Text = "Додати";
            btnAddGenre.UseVisualStyleBackColor = true;
            btnAddGenre.Click += btnAddGenre_Click;
            // 
            // txtAddGenreName
            // 
            txtAddGenreName.Location = new Point(313, 34);
            txtAddGenreName.Name = "txtAddGenreName";
            txtAddGenreName.Size = new Size(100, 23);
            txtAddGenreName.TabIndex = 38;
            // 
            // btnBackToMenu3
            // 
            btnBackToMenu3.Location = new Point(678, 63);
            btnBackToMenu3.Name = "btnBackToMenu3";
            btnBackToMenu3.Size = new Size(106, 22);
            btnBackToMenu3.TabIndex = 10;
            btnBackToMenu3.Text = "Назад до меню";
            btnBackToMenu3.UseVisualStyleBackColor = true;
            btnBackToMenu3.Click += btnBackToMenu3_Click;
            // 
            // btnSearch3
            // 
            btnSearch3.Location = new Point(3, 63);
            btnSearch3.Margin = new Padding(3, 2, 3, 2);
            btnSearch3.Name = "btnSearch3";
            btnSearch3.Size = new Size(82, 22);
            btnSearch3.TabIndex = 9;
            btnSearch3.Text = "Пошук";
            btnSearch3.UseVisualStyleBackColor = true;
            btnSearch3.Click += btnSearch3_Click;
            // 
            // labelID3
            // 
            labelID3.AutoSize = true;
            labelID3.Location = new Point(43, 17);
            labelID3.Name = "labelID3";
            labelID3.Size = new Size(49, 15);
            labelID3.TabIndex = 8;
            labelID3.Text = "Пошук:";
            labelID3.Click += labelID3_Click;
            // 
            // btnDel3
            // 
            btnDel3.Location = new Point(91, 63);
            btnDel3.Margin = new Padding(3, 2, 3, 2);
            btnDel3.Name = "btnDel3";
            btnDel3.Size = new Size(82, 22);
            btnDel3.TabIndex = 6;
            btnDel3.Text = "Видалити";
            btnDel3.UseVisualStyleBackColor = true;
            btnDel3.Click += btnDel3_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(3, 34);
            textBox3.Margin = new Padding(3, 2, 3, 2);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(170, 23);
            textBox3.TabIndex = 5;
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
            // ReturnBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(803, 554);
            Controls.Add(tabControl1);
            Name = "ReturnBookForm";
            Text = "Довідник";
            Load += ReturnBookForm_Load;
            tabControl1.ResumeLayout(false);
            Автори.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            Видавництва.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            Жанри.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Автори;
        private GroupBox groupBox1;
        private Button btnBackToMenu1;
        private Button btnSearch1;
        private Label labelID1;
        private Button btnDel1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private TabPage Видавництва;
        private GroupBox groupBox2;
        private Button btnBackToMenu2;
        private Button btnSearch2;
        private Label labelID2;
        private Button btnDel2;
        private TextBox textBox2;
        private DataGridView dataGridView2;
        private TabPage Жанри;
        private GroupBox groupBox3;
        private Button btnBackToMenu3;
        private Button btnSearch3;
        private Label labelID3;
        private Button btnDel3;
        private TextBox textBox3;
        private DataGridView dataGridView3;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnAddAuthor;
        private TextBox txtAddAuthLastName;
        private TextBox txtAddAuthMiddleName;
        private TextBox txtAddAuthFirstName;
        private Label label5;
        private Label Телефон;
        private Label Адреса;
        private Label label8;
        private Button btnAddPublisher;
        private TextBox txtAddPubName;
        private TextBox txtAddPubPhone;
        private TextBox txtAddPubAddress;
        private Label label6;
        private Label label10;
        private Button btnAddGenre;
        private TextBox txtAddGenreName;
    }
}