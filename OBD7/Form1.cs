using Microsoft.Data.SqlClient;
using System.Reflection;
using System.IO;
using System;
using System.Windows.Forms;

namespace OBD7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string? executablePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string connectionFile = Path.Combine(executablePath ?? "", "DBConnectionString");


                if (!File.Exists(connectionFile))
                {
                    MessageBox.Show("Файл конфігурації не знайдено!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string baseConnectionString = File.ReadAllText(connectionFile).Trim();

                if (!baseConnectionString.EndsWith(";")) baseConnectionString += ";";

                string login = textBox_login.Text.Trim();
                string password = textBox2.Text.Trim();

                string loginPart = "User ID=" + login + ";";
                string passPart = "Password=" + password + ";";
                string finalConnString = baseConnectionString + loginPart + passPart;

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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}