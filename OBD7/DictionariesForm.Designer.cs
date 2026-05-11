namespace OBD7
{
    partial class DictionariesForm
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
            TabPage проф;
            boxbooks = new GroupBox();
            button2 = new Button();
            btnConfirmReturn = new Button();
            textBoxReturn = new TextBox();
            label1 = new Label();
            btnBackToMenu1 = new Button();
            btnSearchDir = new Button();
            labelID = new Label();
            btnDeleteDir = new Button();
            txtDirID = new TextBox();
            dataGridView1 = new DataGridView();
            tabControlDictionaries = new TabControl();
            проф = new TabPage();
            проф.SuspendLayout();
            boxbooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControlDictionaries.SuspendLayout();
            SuspendLayout();
            // 
            // проф
            // 
            проф.Controls.Add(boxbooks);
            проф.Controls.Add(dataGridView1);
            проф.Location = new Point(4, 24);
            проф.Name = "проф";
            проф.Padding = new Padding(3);
            проф.Size = new Size(801, 584);
            проф.TabIndex = 0;
            проф.Text = "Простір";
            проф.UseVisualStyleBackColor = true;
            проф.Click += проф_Click;
            // 
            // boxbooks
            // 
            boxbooks.Controls.Add(button2);
            boxbooks.Controls.Add(btnConfirmReturn);
            boxbooks.Controls.Add(textBoxReturn);
            boxbooks.Controls.Add(label1);
            boxbooks.Controls.Add(btnBackToMenu1);
            boxbooks.Controls.Add(btnSearchDir);
            boxbooks.Controls.Add(labelID);
            boxbooks.Controls.Add(btnDeleteDir);
            boxbooks.Controls.Add(txtDirID);
            boxbooks.Location = new Point(0, 431);
            boxbooks.Margin = new Padding(3, 2, 3, 2);
            boxbooks.Name = "boxbooks";
            boxbooks.Padding = new Padding(3, 2, 3, 2);
            boxbooks.Size = new Size(795, 154);
            boxbooks.TabIndex = 2;
            boxbooks.TabStop = false;
            boxbooks.Text = "Керування Профілем";
            boxbooks.Enter += boxbooks_Enter;
            // 
            // button2
            // 
            button2.Location = new Point(159, 65);
            button2.Name = "button2";
            button2.Size = new Size(102, 39);
            button2.TabIndex = 14;
            button2.Text = "Оновити список";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnRefresh_Click;
            // 
            // btnConfirmReturn
            // 
            btnConfirmReturn.Location = new Point(8, 65);
            btnConfirmReturn.Name = "btnConfirmReturn";
            btnConfirmReturn.Size = new Size(122, 39);
            btnConfirmReturn.TabIndex = 13;
            btnConfirmReturn.Text = "Підтвердити повернення";
            btnConfirmReturn.UseVisualStyleBackColor = true;
            btnConfirmReturn.Click += btnConfirmReturn_Click;
            // 
            // textBoxReturn
            // 
            textBoxReturn.Location = new Point(8, 36);
            textBoxReturn.Name = "textBoxReturn";
            textBoxReturn.Size = new Size(253, 23);
            textBoxReturn.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 18);
            label1.Name = "label1";
            label1.Size = new Size(226, 15);
            label1.TabIndex = 11;
            label1.Text = "Введіть Назву або ISBN для повернення:";
            label1.Click += label1_Click;
            // 
            // btnBackToMenu1
            // 
            btnBackToMenu1.Location = new Point(680, 81);
            btnBackToMenu1.Name = "btnBackToMenu1";
            btnBackToMenu1.Size = new Size(106, 23);
            btnBackToMenu1.TabIndex = 10;
            btnBackToMenu1.Text = "Назад до меню";
            btnBackToMenu1.UseVisualStyleBackColor = true;
            btnBackToMenu1.Click += btnBackToMenu_Click;
            // 
            // btnSearchDir
            // 
            btnSearchDir.Location = new Point(267, 65);
            btnSearchDir.Margin = new Padding(3, 2, 3, 2);
            btnSearchDir.Name = "btnSearchDir";
            btnSearchDir.Size = new Size(82, 39);
            btnSearchDir.TabIndex = 9;
            btnSearchDir.Text = "Пошук";
            btnSearchDir.UseVisualStyleBackColor = true;
            btnSearchDir.Click += btnSearchDir_Click;
            // 
            // labelID
            // 
            labelID.AutoSize = true;
            labelID.Location = new Point(267, 18);
            labelID.Name = "labelID";
            labelID.Size = new Size(163, 15);
            labelID.TabIndex = 8;
            labelID.Text = "Назва, ISBN або Користувач:";
            labelID.Click += labelID_Click;
            // 
            // btnDeleteDir
            // 
            btnDeleteDir.Location = new Point(355, 65);
            btnDeleteDir.Margin = new Padding(3, 2, 3, 2);
            btnDeleteDir.Name = "btnDeleteDir";
            btnDeleteDir.Size = new Size(82, 39);
            btnDeleteDir.TabIndex = 6;
            btnDeleteDir.Text = "Видалити";
            btnDeleteDir.UseVisualStyleBackColor = true;
            btnDeleteDir.Click += btnDeleteDir_Click;
            // 
            // txtDirID
            // 
            txtDirID.Location = new Point(267, 36);
            txtDirID.Margin = new Padding(3, 2, 3, 2);
            txtDirID.Name = "txtDirID";
            txtDirID.Size = new Size(170, 23);
            txtDirID.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(795, 426);
            dataGridView1.TabIndex = 0;
            // 
            // tabControlDictionaries
            // 
            tabControlDictionaries.Controls.Add(проф);
            tabControlDictionaries.Location = new Point(-1, 0);
            tabControlDictionaries.Name = "tabControlDictionaries";
            tabControlDictionaries.SelectedIndex = 0;
            tabControlDictionaries.Size = new Size(809, 612);
            tabControlDictionaries.TabIndex = 2;
            // 
            // DictionariesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 629);
            Controls.Add(tabControlDictionaries);
            Name = "DictionariesForm";
            Text = "ДАНІ";
            Load += DictionariesForm_Load;
            проф.ResumeLayout(false);
            boxbooks.ResumeLayout(false);
            boxbooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControlDictionaries.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox boxbooks;
        private Button btnBackToMenu1;
        private Button btnSearchDir;
        private Label labelID;
        private Button btnDeleteDir;
        private TextBox txtDirID;
        private DataGridView dataGridView1;
        private TabControl tabControlDictionaries;
        private Label label1;
        private TextBox textBoxReturn;
        private Button button2;
        private Button btnConfirmReturn;
    }
}