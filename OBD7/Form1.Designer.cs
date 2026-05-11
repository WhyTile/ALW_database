namespace OBD7
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBox_login = new TextBox();
            textBox2 = new TextBox();
            btnLogin = new Button();
            button2 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(97, 90);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 0;
            label1.Text = "Логін";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(97, 139);
            label2.Name = "label2";
            label2.Size = new Size(63, 21);
            label2.TabIndex = 1;
            label2.Text = "Пароль";
            label2.Click += label2_Click;
            // 
            // textBox_login
            // 
            textBox_login.Location = new Point(97, 113);
            textBox_login.Name = "textBox_login";
            textBox_login.Size = new Size(156, 23);
            textBox_login.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(97, 163);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(156, 23);
            textBox2.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(97, 192);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 28);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Вхід";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(178, 192);
            button2.Name = "button2";
            button2.Size = new Size(75, 28);
            button2.TabIndex = 5;
            button2.Text = "Вихід";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(93, 300);
            label3.Name = "label3";
            label3.Size = new Size(150, 60);
            label3.TabIndex = 6;
            label3.Text = "Виконав:\r\nстудент групи  КН-24002б\r\nКиївський Єгор Юрійович\r\n\r\n";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(93, 9);
            label4.Name = "label4";
            label4.Size = new Size(160, 37);
            label4.TabIndex = 7;
            label4.Text = "БІБЛІОТЕКА";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(83, 65);
            label5.Name = "label5";
            label5.Size = new Size(182, 13);
            label5.TabIndex = 8;
            label5.Text = "Система управління бібліотекаю";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 425);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(btnLogin);
            Controls.Add(textBox2);
            Controls.Add(textBox_login);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Авторизація";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox_login;
        private TextBox textBox2;
        private Button btnLogin;
        private Button button2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
