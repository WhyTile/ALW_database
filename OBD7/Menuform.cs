using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace OBD7
{
    public partial class Menuform : Form
    {
        private readonly string _connectionString = string.Empty;
        private readonly string _role = string.Empty;

        public Menuform()
        {
            InitializeComponent();
        }
        public Menuform(string role, string connectionString) : this()
        {
            _role = role;
            _connectionString = connectionString;
        }

        private void Menuform_Load(object sender, EventArgs e)
        {
            labelrole.Text = _role;

            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_connectionString);
                labeluser.Text = builder.UserID;
            }
            catch
            {
                labeluser.Text = "Unknown";
            }

            bool isAdmin = !string.IsNullOrWhiteSpace(_role) && _role.Trim().ToLower() == "admin";

            if (isAdmin)
            {
                btnAdminStats.Visible = true;
                btnAdminStats.Enabled = true;

                btnDictionaries.Text = "Усі користувачі";
            }
            else
            {
                btnAdminStats.Visible = false;

                btnDictionaries.Text = "МІЙ ПРОФІЛЬ";
            }
        }

        private void btnOpenMain_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm(_role, _connectionString);
            main.Show();
        }

        private void btnDictionaries_Click(object sender, EventArgs e)
        {
            DictionariesForm dictForm = new DictionariesForm(_role, _connectionString);
            dictForm.Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            ReturnBookForm returnform = new ReturnBookForm(_role, _connectionString);
            returnform.ShowDialog(); 
        }

        private void btnAdminStats_Click(object sender, EventArgs e)
        {
            AdminStatsForm adminForm = new AdminStatsForm(_connectionString);
            adminForm.Show();
        }

        private void btnSwitchUser_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
    }
}