using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace OBD7
{
    public partial class DictionariesForm : Form
    {
        private string _connString;
        private string _role;
        private string _login;

        public DictionariesForm(string role, string connString)
        {
            InitializeComponent();
            _role = role;
            _connString = connString;

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_connString);
            _login = builder.UserID;
        }

        private void DictionariesForm_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            bool isAdmin = _role?.Trim().ToLower() == "admin";

            if (isAdmin)
            {
                boxbooks.Text = "Керування Профілями";
                button2.Visible = true;
                textBoxReturn.Visible = false;
                btnConfirmReturn.Visible = false;

                foreach (Control c in boxbooks.Controls)
                {
                    if (c is Label && c.Text.Contains("повернення")) c.Visible = false;
                }

                labelID.Text = "Назва, ISBN або Користувач:";
                labelID.Visible = true;
                txtDirID.Visible = true;
                btnSearchDir.Visible = true;
                btnDeleteDir.Visible = true;
            }
            else
            {
                labelID.Visible = false;
                txtDirID.Visible = false;
                btnSearchDir.Visible = false;
                btnDeleteDir.Visible = false;
                button2.Visible = true;
            }

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = @"
                        WITH LatestEntries AS (
                            SELECT v.ВидачаID, 
                                   k.Назва AS [Назва книги], 
                                   k.ISBN, 
                                   CASE WHEN v.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Користувач],
                                   v.ЧитачID,
                                   v.[Дата Видачі], 
                                   v.[Дата Повернення], 
                                   v.Статус,
                                   ROW_NUMBER() OVER (PARTITION BY v.КнигаID, v.ЧитачID ORDER BY v.ВидачаID DESC) as RowNum
                            FROM Видачі v
                            JOIN Книги k ON v.КнигаID = k.КнигаID
                            LEFT JOIN Читачі c ON v.ЧитачID = c.ЧитачID
                        )
                        SELECT ВидачаID, [Назва книги], ISBN, [Користувач], [Дата Видачі], [Дата Повернення], Статус
                        FROM LatestEntries
                        WHERE RowNum = 1";

                    if (_role?.Trim().ToLower() != "admin")
                    {
                        sql += " AND ЧитачID = 1";
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
                        if (col.HeaderText == "Користувач" && _role?.Trim().ToLower() != "admin")
                            col.Visible = false;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
        }

        private void btnSearchDir_Click(object sender, EventArgs e)
        {
            string search = txtDirID.Text.Trim();

            if (string.IsNullOrEmpty(search) && dataGridView1.CurrentRow != null)
            {
                search = dataGridView1.CurrentRow.Cells["Назва книги"]?.Value?.ToString() ?? "";
            }

            if (string.IsNullOrEmpty(search))
            {
                LoadData();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT v.ВидачаID, k.Назва AS [Назва книги], k.ISBN, 
                               CASE WHEN v.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Користувач],
                               v.[Дата Видачі], v.[Дата Повернення], v.Статус
                        FROM Видачі v
                        JOIN Книги k ON v.КнигаID = k.КнигаID
                        LEFT JOIN Читачі c ON v.ЧитачID = c.ЧитачID
                        WHERE k.Назва LIKE @search OR k.ISBN LIKE @search OR c.ПІБ LIKE @search OR (v.ЧитачID = 1 AND 'GuestLogin' LIKE @search)";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                        if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка пошуку: " + ex.Message); }
        }

        private void btnDeleteDir_Click(object sender, EventArgs e)
        {
            string keyword = txtDirID.Text.Trim();

            if (string.IsNullOrEmpty(keyword) && dataGridView1.CurrentRow != null)
            {
                keyword = dataGridView1.CurrentRow.Cells["Назва книги"]?.Value?.ToString() ?? "";
            }

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Введіть дані або виберіть рядок для видалення!");
                return;
            }

            if (MessageBox.Show($"Видалити записи за запитом: {keyword}?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_connString))
                    {
                        conn.Open();
                        string sql = @"DELETE v FROM Видачі v JOIN Книги k ON v.КнигаID = k.КнигаID 
                                       LEFT JOIN Читачі c ON v.ЧитачID = c.ЧитачID
                                       WHERE k.Назва = @key OR k.ISBN = @key OR c.ПІБ = @key";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@key", keyword);
                        cmd.ExecuteNonQuery();
                        LoadData();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Помилка видалення: " + ex.Message); }
            }
        }

        private void btnConfirmReturn_Click(object sender, EventArgs e)
        {
            string bookInput = textBoxReturn.Text.Trim();

            if (string.IsNullOrEmpty(bookInput) && dataGridView1.CurrentRow != null)
                bookInput = dataGridView1.CurrentRow.Cells["Назва книги"]?.Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(bookInput)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string findSql = "SELECT TOP 1 v.ВидачаID FROM Видачі v JOIN Книги k ON v.КнигаID = k.КнигаID " +
                                     "WHERE (k.Назва = @input OR k.ISBN = @input) AND v.Статус = N'Видано' ORDER BY v.ВидачаID DESC";
                    SqlCommand cmdFind = new SqlCommand(findSql, conn);
                    cmdFind.Parameters.AddWithValue("@input", bookInput);
                    object result = cmdFind.ExecuteScalar();

                    if (result != null)
                    {
                        SqlCommand cmd = new SqlCommand("Оформити_Повернення", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_ВидачаID", result);
                        cmd.ExecuteNonQuery();
                        LoadData();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void btnBackToMenu_Click(object sender, EventArgs e) => this.Close();
        private void проф_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void labelID_Click(object sender, EventArgs e)
        {

        }
    }
}