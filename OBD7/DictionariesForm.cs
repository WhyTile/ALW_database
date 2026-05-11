using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OBD7
{
    public partial class DictionariesForm : Form
    {
        private string _connString;
        private string _role;
        private string _login;
        private const string COL_EDIT = "colEditDir";

        public DictionariesForm(string role, string connString)
        {
            InitializeComponent();
            _role = role;
            _connString = connString;

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(_connString);
            _login = builder.UserID;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void DictionariesForm_Load(object sender, EventArgs e)
        {
            UITheme.Apply(this);

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            bool isAdmin = _role?.Trim().ToLower() == "admin";

            UITheme.ApplyButtonKind(btnSearchDir, ButtonKind.Primary);
            UITheme.ApplyButtonKind(btnDeleteDir, ButtonKind.Danger);
            UITheme.ApplyButtonKind(btnConfirmReturn, ButtonKind.Primary);
            UITheme.ApplyButtonKind(button2, ButtonKind.Secondary);
            UITheme.ApplyButtonKind(btnBackToMenu1, ButtonKind.Secondary);

            if (isAdmin)
            {
                boxbooks.Text = "Керування Профілями (Адмін)";
                button2.Visible = true;
                textBoxReturn.Visible = false;
                btnConfirmReturn.Visible = false;

                foreach (Control c in boxbooks.Controls)
                {
                    if (c is Label && c.Text.Contains("повернення")) c.Visible = false;
                }

                labelID.Text = "Пошук (Назва, ISBN або Користувач):";
                labelID.Visible = true;
                txtDirID.Visible = true;
                btnSearchDir.Visible = true;
                btnDeleteDir.Visible = true;

                dataGridView1.CellClick += DataGridView1_CellClick;
            }
            else
            {
                boxbooks.Text = "Керування профілем";
                labelID.Visible = false;
                txtDirID.Visible = false;
                btnSearchDir.Visible = false;
                btnDeleteDir.Visible = false;
                button2.Visible = true;
                textBoxReturn.Visible = true;
                btnConfirmReturn.Visible = true;
            }

            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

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
                        LEFT JOIN Читачі c ON v.ЧитачID = c.ЧитачID";

                    if (_role?.Trim().ToLower() != "admin")
                    {
                        sql += " WHERE v.ЧитачID = 1";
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

                    if (_role?.Trim().ToLower() == "admin")
                    {
                        AddEditColumn();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
        }

        private void AddEditColumn()
        {
            if (dataGridView1.Columns.Contains(COL_EDIT)) return;

            var editCol = new DataGridViewButtonColumn
            {
                Name = COL_EDIT,
                HeaderText = "",
                Text = "✏ Статус",
                UseColumnTextForButtonValue = true,
                Width = 100,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = {
                    BackColor = UITheme.AccentBlue,
                    ForeColor = Color.White,
                    Font = UITheme.FontBtnSmall,
                    SelectionBackColor = UITheme.AccentBlue,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dataGridView1.Columns.Add(editCol);
        }

        private void DataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == COL_EDIT)
            {
                var row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["ВидачаID"].Value == null || row.Cells["ВидачаID"].Value == DBNull.Value) return;

                int issueId = Convert.ToInt32(row.Cells["ВидачаID"].Value);
                string title = row.Cells["Назва книги"].Value?.ToString() ?? "";
                string user = row.Cells["Користувач"].Value?.ToString() ?? "";
                string status = row.Cells["Статус"].Value?.ToString() ?? "Видано";

                ShowEditDirDialog(issueId, title, user, status);
            }
        }

        private void ShowEditDirDialog(int issueId, string bookTitle, string userName, string currentStatus)
        {
            using var dlg = new Form();
            dlg.Text = "📝 Редагування статусу";
            dlg.Size = new Size(420, 260);
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.BackColor = UITheme.BgDark;

            var lblInfo = new Label
            {
                Text = $"Книга: {bookTitle}\nЧитач: {userName}",
                ForeColor = UITheme.TextPrimary,
                Font = UITheme.FontBody,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            dlg.Controls.Add(lblInfo);

            var lblStatus = new Label { Text = "Поточний статус:", ForeColor = UITheme.TextSecondary, Font = UITheme.FontLabel, AutoSize = true, Location = new Point(20, 80) };
            var cmbStatus = new ComboBox { Location = new Point(20, 105), Size = new Size(360, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "Видано", "Повернено" });
            cmbStatus.SelectedItem = currentStatus;

            cmbStatus.BackColor = UITheme.BgSurface;
            cmbStatus.ForeColor = UITheme.TextPrimary;
            cmbStatus.FlatStyle = FlatStyle.Flat;

            dlg.Controls.Add(lblStatus);
            dlg.Controls.Add(cmbStatus);

            var btnSave = new Button { Text = "💾 Зберегти", Location = new Point(20, 160), Size = new Size(130, 36) };
            UITheme.ApplyButtonKind(btnSave, ButtonKind.Primary);

            var btnCancel = new Button { Text = "Скасувати", Location = new Point(165, 160), Size = new Size(110, 36), DialogResult = DialogResult.Cancel };
            UITheme.ApplyButtonKind(btnCancel, ButtonKind.Secondary);

            btnSave.Click += (s, ev) =>
            {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();
                    string newStatus = cmbStatus.SelectedItem?.ToString() ?? "Видано";
                    string sql;

                    if (newStatus == "Повернено")
                        sql = "UPDATE Видачі SET Статус = N'Повернено', [Дата Повернення] = ISNULL([Дата Повернення], GETDATE()) WHERE ВидачаID = @id";
                    else
                        sql = "UPDATE Видачі SET Статус = N'Видано', [Дата Повернення] = NULL WHERE ВидачаID = @id";

                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", issueId);
                    cmd.ExecuteNonQuery();

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();

                    LoadData();
                    MessageBox.Show("Статус успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Помилка БД: " + ex.Message); }
            };

            dlg.Controls.Add(btnSave);
            dlg.Controls.Add(btnCancel);
            dlg.AcceptButton = btnSave;
            dlg.ShowDialog(this);
        }

        private void btnSearchDir_Click(object sender, EventArgs e)
        {
            string search = txtDirID.Text.Trim();
            if (string.IsNullOrEmpty(search)) { LoadData(); return; }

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
                        WHERE k.Назва LIKE @search OR k.ISBN LIKE @search OR c.ПІБ LIKE @search";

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

        private void btnConfirmReturn_Click(object sender, EventArgs e)
        {
            int issueId = -1;
            string bookInput = textBoxReturn.Text.Trim();

            // ЗАЛІЗОБЕТОННИЙ СПОСІБ ОТРИМАТИ ВИДІЛЕНИЙ РЯДОК
            int rowIndex = -1;
            if (dataGridView1.SelectedRows.Count > 0)
                rowIndex = dataGridView1.SelectedRows[0].Index;
            else if (dataGridView1.CurrentCell != null)
                rowIndex = dataGridView1.CurrentCell.RowIndex;

            if (rowIndex != -1)
            {
                var row = dataGridView1.Rows[rowIndex];

                // Використовуємо ІНДЕКСИ: 0 - це ВидачаID, 6 - це Статус
                string status = row.Cells[6].Value?.ToString() ?? "";

                // Захист від повторного повернення
                if (status == "Повернено" && string.IsNullOrEmpty(bookInput))
                {
                    MessageBox.Show("Ця книга вже має статус 'Повернено'!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Отримуємо ID
                if (row.Cells[0].Value != null && row.Cells[0].Value != DBNull.Value)
                {
                    issueId = Convert.ToInt32(row.Cells[0].Value);
                }
            }

            // Якщо нічого не виділено і текст порожній
            if (issueId == -1 && string.IsNullOrEmpty(bookInput))
            {
                MessageBox.Show("Виберіть рядок у таблиці (клікніть на книгу) або введіть назву.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();

                    // Резервний пошук по тексту
                    if (issueId == -1)
                    {
                        string findSql = "SELECT TOP 1 v.ВидачаID FROM Видачі v JOIN Книги k ON v.КнигаID = k.КнигаID " +
                                         "WHERE (k.Назва = @input OR k.ISBN = @input) AND v.Статус = N'Видано' ORDER BY v.ВидачаID DESC";
                        using (SqlCommand cmdFind = new SqlCommand(findSql, conn))
                        {
                            cmdFind.Parameters.AddWithValue("@input", bookInput);
                            object result = cmdFind.ExecuteScalar();
                            if (result != null) issueId = Convert.ToInt32(result);
                        }
                    }

                    if (issueId != -1)
                    {
                        using (SqlCommand cmd = new SqlCommand("Оформити_Повернення", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@p_ВидачаID", issueId);
                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        MessageBox.Show("Повернення успішно підтверджено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBoxReturn.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Не вдалося знайти видану книгу для повернення.");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка БД: " + ex.Message); }
        }

        private void btnDeleteDir_Click(object sender, EventArgs e)
        {
            int issueId = -1;
            string keyword = txtDirID.Text.Trim();

            // ЗАЛІЗОБЕТОННИЙ СПОСІБ ОТРИМАТИ ВИДІЛЕНИЙ РЯДОК
            int rowIndex = -1;
            if (dataGridView1.SelectedRows.Count > 0)
                rowIndex = dataGridView1.SelectedRows[0].Index;
            else if (dataGridView1.CurrentCell != null)
                rowIndex = dataGridView1.CurrentCell.RowIndex;

            if (rowIndex != -1)
            {
                var row = dataGridView1.Rows[rowIndex];
                // 0 - це ВидачаID
                if (row.Cells[0].Value != null && row.Cells[0].Value != DBNull.Value)
                {
                    issueId = Convert.ToInt32(row.Cells[0].Value);
                }
            }

            if (issueId == -1 && string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Виберіть рядок для видалення або введіть пошуковий запит.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Ви впевнені, що хочете видалити цей запис?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_connString))
                    {
                        conn.Open();
                        string sql = (issueId != -1)
                            ? "DELETE FROM Видачі WHERE ВидачаID = @id"
                            : "DELETE v FROM Видачі v JOIN Книги k ON v.КнигаID = k.КнигаID WHERE k.Назва = @key OR k.ISBN = @key";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            if (issueId != -1) cmd.Parameters.AddWithValue("@id", issueId);
                            else cmd.Parameters.AddWithValue("@key", keyword);

                            cmd.ExecuteNonQuery();
                        }

                        LoadData();
                        txtDirID.Clear();
                        MessageBox.Show("Запис успішно видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Помилка видалення: " + ex.Message); }
            }
        }

        private void boxbooks_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void labelID_Click(object sender, EventArgs e) { }
        private void проф_Click(object sender, EventArgs e) { }
        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void btnBackToMenu_Click(object sender, EventArgs e) => this.Close();
    }
}