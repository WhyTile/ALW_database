using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace OBD7
{
    public partial class AdminStatsForm : Form
    {
        private string _connString;

        public AdminStatsForm(string connString)
        {
            InitializeComponent();
            _connString = connString;
        }

        private void AdminStatsForm_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadReaders();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0: LoadReaders(); break;
                case 1: LoadDebtors(); break;
                case 2: LoadGeneralStats(); break;
            }
        }

        private void LoadReaders()
        {
            string sql = @"
                SELECT c.ЧитачID, 
                       CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [ПІБ], 
                       c.Телефон, 
                       c.Email, 
                       (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID) AS [Всього взято],
                       (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID AND v.Статус = N'Повернено') AS [Повернено],
                       c.[Дата Реєстрації] 
                FROM Читачі c";
            LoadToGrid(sql, dataGridView1);
        }

        private void LoadDebtors()
        {
            string sql = @"
                SELECT v.ВидачаID, 
                       CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Читач], 
                       k.Назва AS [Книга], 
                       v.[Дата Видачі],
                       DATEDIFF(day, v.[Дата Видачі], GETDATE()) AS [Днів на руках]
                FROM Видачі v
                JOIN Читачі c ON v.ЧитачID = c.ЧитачID
                JOIN Книги k ON v.КнигаID = k.КнигаID
                WHERE v.Статус = N'Видано'
                ORDER BY [Днів на руках] DESC";
            LoadToGrid(sql, dataGridView2);
        }

        private void LoadGeneralStats()
        {
            string sql = @"SELECT 
                            (SELECT COUNT(*) FROM Книги) AS [Всього Книг],
                            (SELECT COUNT(*) FROM Читачі) AS [Всього Читачів],
                            (SELECT COUNT(*) FROM Видачі WHERE Статус = N'Видано') AS [Книг на руках]";
            LoadToGrid(sql, dataGridView3);
        }

        private void LoadToGrid(string sql, DataGridView dgv)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;

                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        if (column.Name.ToUpper().Contains("ID"))
                        {
                            column.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
        }

        private void LoadToGridWithParams(string sql, DataGridView dgv, string searchText)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;

                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        if (column.Name.ToUpper().Contains("ID")) column.Visible = false;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка пошуку: " + ex.Message); }
        }
        private void btnSearch1_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadReaders(); return; }

            string sql = $@"
        SELECT c.ЧитачID, 
               CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [ПІБ], 
               c.Телефон, c.Email,
               (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID) AS [Всього взято],
               (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID AND v.Статус = N'Повернено') AS [Повернено],
               c.[Дата Реєстрації] 
        FROM Читачі c
        WHERE (CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END) LIKE @search 
           OR c.Телефон LIKE @search 
           OR c.Email LIKE @search";

            LoadToGridWithParams(sql, dataGridView1, search);
        }
        private void btnSearch2_Click(object sender, EventArgs e)
        {
            string search = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadDebtors(); return; }

            string sql = $@"
        SELECT v.ВидачаID, 
               CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Читач], 
               k.Назва AS [Книга], 
               v.[Дата Видачі],
               DATEDIFF(day, v.[Дата Видачі], GETDATE()) AS [Днів на руках]
        FROM Видачі v 
        JOIN Читачі c ON v.ЧитачID = c.ЧитачID
        JOIN Книги k ON v.КнигаID = k.КнигаID
        WHERE v.Статус = N'Видано' 
          AND ((CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END) LIKE @search 
               OR k.Назва LIKE @search)";

            LoadToGridWithParams(sql, dataGridView2, search);
        }
        private void btnSearch3_Click(object sender, EventArgs e) { LoadGeneralStats(); }

        private void btnDel1_Click(object sender, EventArgs e)
        {
            string? id = string.IsNullOrWhiteSpace(textBox1.Text) && dataGridView1.CurrentRow != null
                ? dataGridView1.CurrentRow.Cells["ЧитачID"]?.Value?.ToString()
                : textBox1.Text;

            if (!string.IsNullOrEmpty(id))
            {
                ExecuteDelete("Читачі", "ЧитачID", id, LoadReaders);
            }
        }

        private void btnDel2_Click(object sender, EventArgs e)
        {
            string? id = string.IsNullOrWhiteSpace(textBox2.Text) && dataGridView2.CurrentRow != null
                ? dataGridView2.CurrentRow.Cells["ВидачаID"]?.Value?.ToString()
                : textBox2.Text;

            if (!string.IsNullOrEmpty(id))
            {
                ExecuteDelete("Видачі", "ВидачаID", id, LoadDebtors);
            }
        }

        private void btnDel3_Click(object sender, EventArgs e) { MessageBox.Show("На цій вкладці видалення неможливе."); }
        private void btnBackToMenu_Click(object sender, EventArgs e) { this.Close(); }

        private void ExecuteDelete(string table, string idColumn, string? idValue, Action onSuccess)
        {
            if (string.IsNullOrWhiteSpace(idValue))
            {
                MessageBox.Show("Спочатку виберіть рядок або введіть ID!");
                return;
            }

            if (MessageBox.Show($"Видалити запис?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string sql = $"DELETE FROM [{table}] WHERE [{idColumn}] = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", idValue);
                    cmd.ExecuteNonQuery();
                    onSuccess?.Invoke();
                }
            }
            catch
            {
                MessageBox.Show("Неможливо видалити цей запис, оскільки він пов'язаний з іншими даними в базі.");
            }
        }
    }
}