using Microsoft.Data.SqlClient;
using System.IO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OBD7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            UITheme.StyleTextBox(textBox_login);
            UITheme.StyleTextBox(textBox2);

            UITheme.ApplyButtonKind(btnLogin, ButtonKind.Primary);
            UITheme.ApplyButtonKind(button2, ButtonKind.Ghost); 

            label3.ForeColor = UITheme.TextSecondary;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string executablePath = AppDomain.CurrentDomain.BaseDirectory;
                string connectionFile = Path.Combine(executablePath, "DBConnectionString");

                if (!File.Exists(connectionFile))
                {
                    MessageBox.Show("Файл конфігурації не знайдено!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string baseConnectionString = File.ReadAllText(connectionFile).Trim();
                if (!baseConnectionString.EndsWith(";")) baseConnectionString += ";";

                string login = textBox_login.Text.Trim();
                string password = textBox2.Text.Trim();

                string finalConnString = baseConnectionString + "User ID=" + login + ";Password=" + password + ";";

                using (SqlConnection connection = new SqlConnection(finalConnString))
                {
                    connection.Open();
                    string role = (login.ToLower().Contains("admin")) ? "Admin" : "Guest";
                    Menuform menu = new Menuform(role, finalConnString);
                    menu.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка авторизації: \n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e) => Application.Exit();
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}