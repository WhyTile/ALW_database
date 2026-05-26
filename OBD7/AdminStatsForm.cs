using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace OBD7
{
    public partial class AdminStatsForm : Form
    {
        private string _connString;
        private const string COL_EDIT_READER = "colEditReader";
        private const string COL_EDIT_ISSUE = "colEditIssue";

        public AdminStatsForm(string connString)
        {
            InitializeComponent();
            _connString = connString;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void AdminStatsForm_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            foreach (Control ctrl in this.Controls)
            {
                StyleButtonsRecursive(ctrl);
            }

            ConfigureGrid(dataGridView1);
            ConfigureGrid(dataGridView2);
            ConfigureGrid(dataGridView3);

            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView2.CellClick += DataGridView2_CellClick;

            LoadReaders();
        }

        private void StyleButtonsRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    string t = btn.Text.ToLower();
                    if (t.Contains("пошук") || t.Contains("search")) UITheme.ApplyButtonKind(btn, ButtonKind.Primary);
                    else if (t.Contains("видалити") || t.Contains("del")) UITheme.ApplyButtonKind(btn, ButtonKind.Danger);
                    else UITheme.ApplyButtonKind(btn, ButtonKind.Secondary);
                }
                if (c.HasChildren) StyleButtonsRecursive(c);
            }
        }

        private void ConfigureGrid(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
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

        #region Завантаження даних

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
            AddEditColumn(dataGridView1, COL_EDIT_READER, "✏ Профіль");
        }

        private void LoadDebtors()
        {
            string sql = @"
                SELECT v.ВидачаID, 
                       CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Читач], 
                       k.Назва AS [Книга], 
                       v.[Дата Видачі],
                       DATEDIFF(day, v.[Дата Видачі], GETDATE()) AS [Днів на руках],
                       v.Статус
                FROM Видачі v
                JOIN Читачі c ON v.ЧитачID = c.ЧитачID
                JOIN Книги k ON v.КнигаID = k.КнигаID
                WHERE v.Статус = N'Видано'
                ORDER BY [Днів на руках] DESC";
            LoadToGrid(sql, dataGridView2);
            AddEditColumn(dataGridView2, COL_EDIT_ISSUE, "✏ Статус");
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
                        if (column.Name.ToUpper().Contains("ID")) column.Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
        }

        private void AddEditColumn(DataGridView dgv, string colName, string text)
        {
            if (dgv.Columns.Contains(colName)) return;
            var col = new DataGridViewButtonColumn
            {
                Name = colName,
                HeaderText = "",
                Text = text,
                UseColumnTextForButtonValue = true,
                Width = 100,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = { BackColor = UITheme.AccentBlue, ForeColor = Color.White }
            };
            dgv.Columns.Add(col);
        }

        #endregion

        #region Логіка редагування (ЗАХИСТ ВІД NULL)

        private void DataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView1.Columns[e.ColumnIndex].Name == COL_EDIT_READER)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                if (row.Cells["ЧитачID"].Value == null || row.Cells["ЧитачID"].Value == DBNull.Value) return;

                int id = Convert.ToInt32(row.Cells["ЧитачID"].Value);
                string name = row.Cells["ПІБ"].Value?.ToString() ?? "";
                string phone = row.Cells["Телефон"].Value?.ToString() ?? "";
                string email = row.Cells["Email"].Value?.ToString() ?? "";
                ShowEditReaderDialog(id, name, phone, email);
            }
        }

        private void DataGridView2_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView2.Columns[e.ColumnIndex].Name == COL_EDIT_ISSUE)
            {
                var row = dataGridView2.Rows[e.RowIndex];
                if (row.Cells["ВидачаID"].Value == null || row.Cells["ВидачаID"].Value == DBNull.Value) return;

                int id = Convert.ToInt32(row.Cells["ВидачаID"].Value);
                string reader = row.Cells["Читач"].Value?.ToString() ?? "";
                string book = row.Cells["Книга"].Value?.ToString() ?? "";
                ShowEditIssueDialog(id, reader, book);
            }
        }

        private void ShowEditReaderDialog(int id, string name, string phone, string email)
        {
            using var dlg = new Form();
            dlg.Text = "Редагувати профіль читача";
            dlg.Size = new Size(420, 280);
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.BackColor = UITheme.BgDark;

            var lblN = new Label { Text = "ПІБ:", ForeColor = UITheme.TextSecondary, Location = new Point(20, 20), AutoSize = true };
            var tbN = new TextBox { Text = name, Location = new Point(20, 40), Size = new Size(360, 26) };
            UITheme.StyleTextBox(tbN);

            var lblP = new Label { Text = "Телефон:", ForeColor = UITheme.TextSecondary, Location = new Point(20, 80), AutoSize = true };
            var tbP = new TextBox { Text = phone, Location = new Point(20, 100), Size = new Size(360, 26) };
            UITheme.StyleTextBox(tbP);

            var lblE = new Label { Text = "Email:", ForeColor = UITheme.TextSecondary, Location = new Point(20, 140), AutoSize = true };
            var tbE = new TextBox { Text = email, Location = new Point(20, 160), Size = new Size(360, 26) };
            UITheme.StyleTextBox(tbE);

            var btnSave = new Button { Text = "💾 Зберегти", Location = new Point(20, 200), Size = new Size(130, 36) };
            UITheme.ApplyButtonKind(btnSave, ButtonKind.Primary);

            btnSave.Click += (s, e) => {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();
                    var cmd = new SqlCommand("UPDATE Читачі SET ПІБ=@n, Телефон=@p, Email=@e WHERE ЧитачID=@id", conn);
                    cmd.Parameters.AddWithValue("@n", tbN.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", tbP.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", tbE.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    dlg.DialogResult = DialogResult.OK;
                    LoadReaders();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };

            dlg.Controls.AddRange(new Control[] { lblN, tbN, lblP, tbP, lblE, tbE, btnSave });
            dlg.ShowDialog();
        }

        private void ShowEditIssueDialog(int id, string reader, string book)
        {
            using var dlg = new Form();
            dlg.Text = "Змінити статус видачі";
            dlg.Size = new Size(400, 200);
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.BackColor = UITheme.BgDark;

            var lbl = new Label { Text = $"Читач: {reader}\nКнига: {book}", ForeColor = UITheme.TextPrimary, Location = new Point(20, 20), AutoSize = true };

            var btnReturn = new Button { Text = "✅ Повернути книгу", Location = new Point(20, 100), Size = new Size(180, 40) };
            UITheme.ApplyButtonKind(btnReturn, ButtonKind.Primary);

            btnReturn.Click += (s, e) => {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();

                    var cmd = new SqlCommand("Оформити_Повернення", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_ВидачаID", id);

                    cmd.ExecuteNonQuery();
                    dlg.DialogResult = DialogResult.OK;
                    LoadDebtors();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };

            dlg.Controls.AddRange(new Control[] { lbl, btnReturn });
            dlg.ShowDialog();
        }

        #endregion

        #region Пошук та видалення 
        private void btnSearch1_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadReaders(); return; }
            string sql = @"SELECT c.ЧитачID, CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [ПІБ], c.Телефон, c.Email,
                           (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID) AS [Всього взято],
                           (SELECT COUNT(*) FROM Видачі v WHERE v.ЧитачID = c.ЧитачID AND v.Статус = N'Повернено') AS [Повернено],
                           c.[Дата Реєстрації] FROM Читачі c
                           WHERE (CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END) LIKE @search OR c.Телефон LIKE @search OR c.Email LIKE @search";
            LoadToGridWithParams(sql, dataGridView1, search);
            AddEditColumn(dataGridView1, COL_EDIT_READER, "✏ Профіль");
        }

        private void btnSearch2_Click(object sender, EventArgs e)
        {
            string search = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadDebtors(); return; }
            string sql = @"SELECT v.ВидачаID, CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END AS [Читач], k.Назва AS [Книга], 
                           v.[Дата Видачі], DATEDIFF(day, v.[Дата Видачі], GETDATE()) AS [Днів на руках]
                           FROM Видачі v JOIN Читачі c ON v.ЧитачID = c.ЧитачID JOIN Книги k ON v.КнигаID = k.КнигаID
                           WHERE v.Статус = N'Видано' AND ((CASE WHEN c.ЧитачID = 1 THEN 'GuestLogin' ELSE c.ПІБ END) LIKE @search OR k.Назва LIKE @search)";
            LoadToGridWithParams(sql, dataGridView2, search);
            AddEditColumn(dataGridView2, COL_EDIT_ISSUE, "✏ Статус");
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
                    foreach (DataGridViewColumn col in dgv.Columns) if (col.Name.ToUpper().Contains("ID")) col.Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка пошуку: " + ex.Message); }
        }

        private void btnSearch3_Click(object sender, EventArgs e) => LoadGeneralStats();

        private void btnDel1_Click(object sender, EventArgs e)
        {
            string? id = string.IsNullOrWhiteSpace(textBox1.Text) && dataGridView1.CurrentRow != null
                ? dataGridView1.CurrentRow.Cells["ЧитачID"]?.Value?.ToString() : textBox1.Text;
            if (!string.IsNullOrEmpty(id)) ExecuteDelete("Читачі", "ЧитачID", id, LoadReaders);
        }

        private void btnDel2_Click(object sender, EventArgs e)
        {
            string? id = string.IsNullOrWhiteSpace(textBox2.Text) && dataGridView2.CurrentRow != null
                ? dataGridView2.CurrentRow.Cells["ВидачаID"]?.Value?.ToString() : textBox2.Text;
            if (!string.IsNullOrEmpty(id)) ExecuteDelete("Видачі", "ВидачаID", id, LoadDebtors);
        }

        private void btnDel3_Click(object sender, EventArgs e) => MessageBox.Show("На цій вкладці видалення неможливе.");
        private void btnBackToMenu_Click(object sender, EventArgs e) => this.Close();

        private void ExecuteDelete(string table, string idColumn, string? idValue, Action onSuccess)
        {
            if (string.IsNullOrWhiteSpace(idValue)) { MessageBox.Show("Виберіть рядок або введіть ID!"); return; }
            if (MessageBox.Show("Видалити запис?", "Підтвердження", MessageBoxButtons.YesNo) == DialogResult.No) return;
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
            catch { MessageBox.Show("Неможливо видалити цей запис, оскільки він пов'язаний з іншими даними."); }
        }
        #endregion
    }
}