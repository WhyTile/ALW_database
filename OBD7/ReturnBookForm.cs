using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace OBD7
{
    public partial class ReturnBookForm : Form
    {
        private string _connString;
        private string _role;

        public ReturnBookForm(string role, string connString)
        {
            InitializeComponent();
            _role = role;
            _connString = connString;
        }

        private void ReturnBookForm_Load(object sender, EventArgs e)
        {
            SetupDataGridView(dataGridView1);
            SetupDataGridView(dataGridView2);
            SetupDataGridView(dataGridView3);

            LoadCurrentTab();

            bool isAdmin = _role?.Trim().ToLower() == "admin";

            textBox1.Visible = textBox2.Visible = textBox3.Visible = true;
            btnDel1.Visible = btnDel2.Visible = btnDel3.Visible = isAdmin;
            labelID1.Text = "Пошук:";

            txtAddAuthLastName.Visible = txtAddAuthFirstName.Visible = txtAddAuthMiddleName.Visible = btnAddAuthor.Visible = isAdmin;
            txtAddPubName.Visible = txtAddPubAddress.Visible = txtAddPubPhone.Visible = btnAddPublisher.Visible = isAdmin;
            txtAddGenreName.Visible = btnAddGenre.Visible = isAdmin;

            SetAddLabelsVisibility(isAdmin);
        }

        private void SetAddLabelsVisibility(bool visible)
        {
            HideLabelsRecursive(this, visible);
        }
        private void HideLabelsRecursive(Control parent, bool visible)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Label lbl && lbl != labelID1)
                {
                    string t = lbl.Text.ToLower();

                    if (t.Contains("додат") || t.Contains("звіщ") || t.Contains("ім'я") ||
                        t.Contains("батьк") || t.Contains("назв") || t.Contains("адрес") ||
                        t.Contains("телеф"))
                    {
                        lbl.Visible = visible;
                    }
                }

                if (ctrl.HasChildren)
                {
                    HideLabelsRecursive(ctrl, visible);
                }
            }
        }

        private void HideAddLabels(bool visible)
        {
            foreach (TabPage tp in tabControl1.TabPages)
            {
                foreach (Control ctrl in tp.Controls)
                {
                    if (ctrl is Label lbl)
                    {
                        if (lbl.Text.Contains("Додати") ||
                            lbl.Text.Contains("Прізвище") ||
                            lbl.Text.Contains("Ім'я") ||
                            lbl.Text.Contains("По батькові") ||
                            lbl.Text.Contains("Назва") ||
                            lbl.Text.Contains("Адреса") ||
                            lbl.Text.Contains("Телефон"))
                        {
                            lbl.Visible = visible;
                        }
                    }
                }
            }
        }

        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
        }

        private void LoadCurrentTab()
        {
            if (tabControl1.SelectedIndex == 0) LoadData("SELECT * FROM Автори", dataGridView1);
            else if (tabControl1.SelectedIndex == 1) LoadData("SELECT * FROM Видавництва", dataGridView2);
            else if (tabControl1.SelectedIndex == 2) LoadData("SELECT * FROM Жанри", dataGridView3);
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e) => LoadCurrentTab();

        #region Додавання записів (Виправлено назви колонок)

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            string lastName = txtAddAuthLastName.Text.Trim();
            string firstName = txtAddAuthFirstName.Text.Trim();
            string middleName = txtAddAuthMiddleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("Прізвище та ім'я є обов'язковими.");
                return;
            }

            string sql = "INSERT INTO Автори (АвторID, Прізвище, [Ім'я], [По батькові]) " +
                         "VALUES ((SELECT ISNULL(MAX(АвторID), 0) + 1 FROM Автори), @lastName, @firstName, @middleName)";

            ExecuteNonQuery(sql, new SqlParameter("@lastName", lastName),
                                 new SqlParameter("@firstName", firstName),
                                 new SqlParameter("@middleName", middleName ?? (object)DBNull.Value));

            txtAddAuthLastName.Clear(); txtAddAuthFirstName.Clear(); txtAddAuthMiddleName.Clear();
            LoadCurrentTab();
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            string name = txtAddPubName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Назва обов'язкова."); return; }

            string sql = "INSERT INTO Видавництва (ВидавництвоID, Назва, Адреса, Телефон) " +
                         "VALUES ((SELECT ISNULL(MAX(ВидавництвоID), 0) + 1 FROM Видавництва), @name, @address, @phone)";

            ExecuteNonQuery(sql, new SqlParameter("@name", name),
                                 new SqlParameter("@address", txtAddPubAddress.Text.Trim()),
                                 new SqlParameter("@phone", txtAddPubPhone.Text.Trim()));

            txtAddPubName.Clear(); txtAddPubAddress.Clear(); txtAddPubPhone.Clear();
            LoadCurrentTab();
        }

        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            string genre = txtAddGenreName.Text.Trim();
            if (string.IsNullOrWhiteSpace(genre)) return;

            string sql = "INSERT INTO Жанри (ЖанрID, [Назва Жанру]) " +
                         "VALUES ((SELECT ISNULL(MAX(ЖанрID), 0) + 1 FROM Жанри), @genre)";

            ExecuteNonQuery(sql, new SqlParameter("@genre", genre));
            txtAddGenreName.Clear();
            LoadCurrentTab();
        }

        #endregion

        #region Пошук (Виправлено назви колонок)

        private void btnSearch1_Click(object sender, EventArgs e)
        {
            string val = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Автори WHERE Прізвище LIKE @search OR [Ім'я] LIKE @search OR CAST(АвторID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView1, val);
        }

        private void btnSearch2_Click(object sender, EventArgs e)
        {
            string val = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Видавництва WHERE Назва LIKE @search OR Адреса LIKE @search OR CAST(ВидавництвоID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView2, val);
        }

        private void btnSearch3_Click(object sender, EventArgs e)
        {
            string val = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(val)) { LoadCurrentTab(); return; }
            string sql = "SELECT * FROM Жанри WHERE [Назва Жанру] LIKE @search OR CAST(ЖанрID AS NVARCHAR) = @val";
            LoadDataWithParam(sql, dataGridView3, val);
        }

        #endregion

        #region Розумне Видалення

        private string? GetIdFromUI(TextBox txt, DataGridView dgv, string columnName)
        {
            if (!string.IsNullOrWhiteSpace(txt.Text)) return txt.Text.Trim();
            return dgv.CurrentRow?.Cells[columnName]?.Value?.ToString();
        }

        private void btnDel1_Click(object sender, EventArgs e) =>
            ExecuteDelete("Автори", "АвторID", "Прізвище", GetIdFromUI(textBox1, dataGridView1, "АвторID"));

        private void btnDel2_Click(object sender, EventArgs e) =>
            ExecuteDelete("Видавництва", "ВидавництвоID", "Назва", GetIdFromUI(textBox2, dataGridView2, "ВидавництвоID"));

        private void btnDel3_Click(object sender, EventArgs e) =>
            ExecuteDelete("Жанри", "ЖанрID", "Назва Жанру", GetIdFromUI(textBox3, dataGridView3, "ЖанрID"));

        private void ExecuteDelete(string table, string pkColumn, string nameColumn, string? pkValue)
        {
            if (string.IsNullOrWhiteSpace(pkValue))
            {
                MessageBox.Show("Виберіть рядок або введіть дані.");
                return;
            }

            if (MessageBox.Show($"Ви дійсно хочете видалити запис '{pkValue}'?", "Увага", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = $@"DELETE FROM [{table}] WHERE CAST([{pkColumn}] AS NVARCHAR) = @id OR [{nameColumn}] = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", pkValue);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0) MessageBox.Show("Запис не знайдено.");
                    LoadCurrentTab();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) 
                    MessageBox.Show("Цей запис неможливо видалити, бо він використовується в таблиці 'Книги'!");
                else
                    MessageBox.Show("Помилка БД: " + ex.Message);
            }
        }

        #endregion

        #region Допоміжні методи

        private void LoadData(string sql, DataGridView dgv)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                    HideIDColumns(dgv);
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void LoadDataWithParam(string sql, DataGridView dgv, string value)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + value + "%");
                    cmd.Parameters.AddWithValue("@val", value);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                    HideIDColumns(dgv);
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка БД: " + ex.Message); }
        }

        private void HideIDColumns(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
        }

        #endregion

        private void btnBackToMenu1_Click(object sender, EventArgs e) => this.Close();
        private void btnBackToMenu2_Click(object sender, EventArgs e) => this.Close();
        private void btnBackToMenu3_Click(object sender, EventArgs e) => this.Close();

        private void labelID1_Click(object sender, EventArgs e)
        {

        }

        private void labelID3_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}